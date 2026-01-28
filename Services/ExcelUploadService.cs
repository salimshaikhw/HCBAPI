using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using Panjab_HCB.Data;
using Panjab_HCB.DTOs;
using Panjab_HCB.Models;

namespace Panjab_HCB.Services;

public class ExcelUploadService
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<ExcelUploadService> _logger;

    public ExcelUploadService(IServiceScopeFactory serviceScopeFactory, ILogger<ExcelUploadService> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    public async Task<ExcelUploadResponseDto> ProcessExcelFileAsync(Stream fileStream)
    {
        var response = new ExcelUploadResponseDto();
        var errors = new ConcurrentBag<ExcelRowErrorDto>();

        try
        {
            using var workbook = new XLWorkbook(fileStream);
            var worksheet = workbook.Worksheets.FirstOrDefault();

            if (worksheet == null)
            {
                response.Success = false;
                response.Message = "No worksheet found in the Excel file";
                return response;
            }

            var totalRows = worksheet.LastRowUsed()?.RowNumber() ?? 0;
            if (totalRows <= 1)
            {
                response.Success = false;
                response.Message = "Excel file is empty or contains only headers";
                return response;
            }

            response.TotalRows = totalRows - 1; // Exclude header row

            // Get column mappings (case-insensitive)
            var columnMap = GetColumnMapping(worksheet);

            // Validate required columns
            var validationResult = ValidateRequiredColumns(columnMap);
            if (!validationResult.isValid)
            {
                response.Success = false;
                response.Message = validationResult.message;
                return response;
            }

            // Process data in batches sequentially (each batch uses its own DbContext)
            var batchSize = 1000;
            var batches = new List<List<int>>();

            for (int i = 2; i <= totalRows; i += batchSize)
            {
                var batch = new List<int>();
                for (int j = i; j < i + batchSize && j <= totalRows; j++)
                {
                    batch.Add(j);
                }
                batches.Add(batch);
            }

            // Process batches sequentially to avoid DbContext threading issues
            foreach (var batch in batches)
            {
                await ProcessBatchAsync(batch, worksheet, columnMap, errors);
            }

            response.SuccessfulRows = response.TotalRows - errors.Count;
            response.FailedRows = errors.Count;

            if (errors.Any())
            {
                response.ErrorExcelFile = GenerateErrorExcel(errors.ToList(), columnMap);
                response.Message = $"Processing completed with {errors.Count} errors. Total: {response.TotalRows}, Success: {response.SuccessfulRows}, Failed: {response.FailedRows}";
                response.Success = response.SuccessfulRows > 0;
            }
            else
            {
                response.Success = true;
                response.Message = $"All {response.TotalRows} rows processed successfully";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing Excel file");
            var innerException = ex.InnerException?.Message ?? ex.Message;
            var fullErrorMessage = $"{ex.Message}";
            if (ex.InnerException != null)
            {
                fullErrorMessage += $" Inner Exception: {innerException}";
            }
            response.Success = false;
            response.Message = $"Error processing Excel file: {fullErrorMessage}";
        }

        return response;
    }

    private Dictionary<string, int> GetColumnMapping(IXLWorksheet worksheet)
    {
        var columnMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var colCount = worksheet.LastColumnUsed()?.ColumnNumber() ?? 0;

        for (int col = 1; col <= colCount; col++)
        {
            var headerValue = worksheet.Cell(1, col).GetString().Trim();
            if (!string.IsNullOrEmpty(headerValue))
            {
                // Normalize: lowercase, trim, and replace multiple spaces with single space
                var normalizedHeader = System.Text.RegularExpressions.Regex.Replace(headerValue.ToLower().Trim(), @"\s+", " ");
                columnMap[normalizedHeader] = col;
                _logger.LogInformation($"Column found: '{normalizedHeader}' at position {col}");
            }
        }

        return columnMap;
    }

    private (bool isValid, string message) ValidateRequiredColumns(Dictionary<string, int> columnMap)
    {
        var requiredColumns = new[]
        {
            "zone", "district", "ac name", "ac no", "booth no",
            "booth locality", "village/ward name", "csc id"
        };

        var missingColumns = requiredColumns.Where(col => !columnMap.ContainsKey(col)).ToList();

        if (missingColumns.Any())
        {
            return (false, $"Missing required columns: {string.Join(", ", missingColumns)}");
        }

        return (true, string.Empty);
    }

    private async Task ProcessBatchAsync(
        List<int> rowNumbers,
        IXLWorksheet worksheet,
        Dictionary<string, int> columnMap,
        ConcurrentBag<ExcelRowErrorDto> errors)
    {
        // Create a new scope for this batch to get a fresh DbContext
        using var scope = _serviceScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // Load existing data from database
        var existingZones = await context.Zones.ToDictionaryAsync(z => z.Name.ToLower(), z => z);
        var existingDistricts = await context.Districts.ToDictionaryAsync(d => $"{d.Name.ToLower()}_{d.Zoneid}", d => d);
        var existingConstituencies = await context.Constituencies.ToDictionaryAsync(c => c.Number, c => c);
        var existingBooths = await context.Booths.ToDictionaryAsync(b => $"{b.Number}_{b.Constituencynumber}", b => b);
        var existingTowns = await context.Towns.ToDictionaryAsync(t => $"{t.Name.ToLower()}_{t.Constituencynumber}", t => t);
        /*    var existingCenters = await context.Centers
                .Where(c => c.CenterUid != null)
                .ToDictionaryAsync(c => c.CenterUid!.ToLower(), c => c); */
        var existingCenters = await context.Centers
        .Where(c => c.CenterUid != null)
        .GroupBy(c => c.CenterUid)
        .Select(g =>
            g.OrderByDescending(x => x.is_active)   // pick active first
             .ThenBy(x => x.Id)                     // fallback tie-breaker
             .First()
        )
        .ToDictionaryAsync(c => c.CenterUid!.ToLower(), c => c);
        var existingMappings = await context.TownCscMappings
            .AsNoTracking()
            .Select(m => new { m.Id, m.Townid, m.Cscid })
            .ToDictionaryAsync(m => $"{m.Townid}_{m.Cscid}", m => new TownCscMapping { Id = m.Id, Townid = m.Townid, Cscid = m.Cscid });

        // Cache for lookups to avoid repeated database queries
        var zoneCache = new ConcurrentDictionary<string, Guid>();
        var districtCache = new ConcurrentDictionary<string, Guid>();
        var constituencyCache = new ConcurrentDictionary<int, Guid>();
        var townCache = new ConcurrentDictionary<string, Guid>();

        var zonesToUpsert = new ConcurrentBag<Zone>();
        var districtsToUpsert = new ConcurrentBag<District>();
        var constituenciesToUpsert = new ConcurrentBag<Constituency>();
        var boothsToUpsert = new ConcurrentBag<Booth>();
        var townsToUpsert = new ConcurrentBag<Town>();
        var centersToUpsert = new ConcurrentBag<Center>();
        var townCscMappingsToCreate = new ConcurrentBag<TownCscMapping>();

        // Locks for thread-safe dictionary modifications
        var zoneLock = new object();
        var districtLock = new object();
        var constituencyLock = new object();
        var boothLock = new object();
        var townLock = new object();
        var centerLock = new object();
        var mappingLock = new object();

        // Process each row in the batch
        await Task.Run(() =>
        {
            Parallel.ForEach(rowNumbers, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, rowNum =>
            {
                try
                {
                    var rowData = ExtractRowData(worksheet, rowNum, columnMap);

                    // Validate row data
                    if (!ValidateRowData(rowData, out var validationError))
                    {
                        errors.Add(new ExcelRowErrorDto
                        {
                            RowNumber = rowNum,
                            ErrorMessage = validationError,
                            RowData = rowData
                        });
                        return;
                    }

                    // Process Zone
                    var zoneName = rowData["zone"];
                    var zoneKey = zoneName.ToLower();
                    var zoneId = zoneCache.GetOrAdd(zoneKey, _ =>
                    {
                        lock (zoneLock)
                        {
                            if (existingZones.TryGetValue(zoneKey, out var existingZone))
                            {
                                // Update existing zone
                                existingZone.Name = zoneName;
                                zonesToUpsert.Add(existingZone);
                                return existingZone.Id;
                            }
                            else
                            {
                                // Create new zone
                                var newZone = new Zone
                                {
                                    Id = Guid.NewGuid(),
                                    Name = zoneName
                                };
                                zonesToUpsert.Add(newZone);
                                existingZones[zoneKey] = newZone;
                                return newZone.Id;
                            }
                        }
                    });

                    // Process District
                    var districtName = rowData["district"];
                    var districtKey = $"{districtName.ToLower()}_{zoneId}";
                    var districtId = districtCache.GetOrAdd(districtKey, _ =>
                    {
                        lock (districtLock)
                        {
                            if (existingDistricts.TryGetValue(districtKey, out var existingDistrict))
                            {
                                // Update existing district
                                existingDistrict.Name = districtName;
                                existingDistrict.Zoneid = zoneId;
                                districtsToUpsert.Add(existingDistrict);
                                return existingDistrict.Id;
                            }
                            else
                            {
                                // Create new district
                                var newDistrict = new District
                                {
                                    Id = Guid.NewGuid(),
                                    Name = districtName,
                                    Zoneid = zoneId
                                };
                                districtsToUpsert.Add(newDistrict);
                                existingDistricts[districtKey] = newDistrict;
                                return newDistrict.Id;
                            }
                        }
                    });

                    // Process Constituency
                    if (!int.TryParse(rowData["ac no"], out var acNo))
                    {
                        errors.Add(new ExcelRowErrorDto
                        {
                            RowNumber = rowNum,
                            ErrorMessage = $"Invalid AC No: {rowData["ac no"]}",
                            RowData = rowData
                        });
                        return;
                    }

                    var constituencyId = constituencyCache.GetOrAdd(acNo, _ =>
                    {
                        lock (constituencyLock)
                        {
                            if (existingConstituencies.TryGetValue(acNo, out var existingConstituency))
                            {
                                // Update existing constituency
                                existingConstituency.Name = rowData["ac name"];
                                existingConstituency.Zoneid = zoneId;
                                existingConstituency.Districtid = districtId;
                                constituenciesToUpsert.Add(existingConstituency);
                                return existingConstituency.Id;
                            }
                            else
                            {
                                // Create new constituency
                                var newConstituency = new Constituency
                                {
                                    Id = Guid.NewGuid(),
                                    Name = rowData["ac name"],
                                    Number = acNo,
                                    Zoneid = zoneId,
                                    Districtid = districtId
                                };
                                constituenciesToUpsert.Add(newConstituency);
                                existingConstituencies[acNo] = newConstituency;
                                return newConstituency.Id;
                            }
                        }
                    });

                    // Process Booth
                    if (!int.TryParse(rowData["booth no"], out var boothNo))
                    {
                        errors.Add(new ExcelRowErrorDto
                        {
                            RowNumber = rowNum,
                            ErrorMessage = $"Invalid Booth No: {rowData["booth no"]}",
                            RowData = rowData
                        });
                        return;
                    }

                    var boothKey = $"{boothNo}_{acNo}";
                    lock (boothLock)
                    {
                        if (existingBooths.TryGetValue(boothKey, out var existingBooth))
                        {
                            // Update existing booth
                            existingBooth.Name = rowData["booth locality"];
                            existingBooth.Constituencynumber = acNo;
                            existingBooth.Blocknumber = 0;
                            boothsToUpsert.Add(existingBooth);
                        }
                        else
                        {
                            // Create new booth
                            var newBooth = new Booth
                            {
                                Id = Guid.NewGuid(),
                                Number = boothNo,
                                Name = rowData["booth locality"],
                                Constituencynumber = acNo,
                                Blocknumber = 0
                            };
                            boothsToUpsert.Add(newBooth);
                            existingBooths[boothKey] = newBooth;
                        }
                    }

                    // Process Town
                    var townName = rowData["village/ward name"];
                    var townKey = $"{townName.ToLower()}_{acNo}";
                    var townId = townCache.GetOrAdd(townKey, _ =>
                    {
                        lock (townLock)
                        {
                            if (existingTowns.TryGetValue(townKey, out var existingTown))
                            {
                                // Update existing town
                                existingTown.Name = townName;
                                existingTown.Constituencynumber = acNo;
                                existingTown.Blocknumber = 0;
                                townsToUpsert.Add(existingTown);
                                return existingTown.Id;
                            }
                            else
                            {
                                // Create new town
                                var newTown = new Town
                                {
                                    Id = Guid.NewGuid(),
                                    Name = townName,
                                    Constituencynumber = acNo,
                                    Blocknumber = 0
                                };
                                townsToUpsert.Add(newTown);
                                existingTowns[townKey] = newTown;
                                return newTown.Id;
                            }
                        }
                    });

                    // Process Center
                    var centerUid = rowData["csc id"];
                    var centerKey = centerUid.ToLower();
                    var address = !string.IsNullOrWhiteSpace(rowData.GetValueOrDefault("kiosk address"))
                        ? rowData["kiosk address"]
                        : rowData.GetValueOrDefault("kiosk address village", "");

                    Guid centerId;


                    lock (centerLock)
                    {


                        if (existingCenters.TryGetValue(centerKey, out var existingCenter) && existingMappings.TryGetValue($"{townId}_{existingCenter.Id}", out var existingMapping) && existingCenter != null)
                        {
                            // Update existing Center (no longer set Townid directly)

                            existingCenter.Name = "";
                            existingCenter.Address = address;
                            existingCenter.is_active = true;
                            centersToUpsert.Add(existingCenter);
                            centerId = existingCenter.Id;



                        }
                        else
                        {
                            // Create new Center (no Townid - using mapping table)
                            centerId = Guid.NewGuid();
                            var newCenter = new Center
                            {
                                Id = centerId,
                                CenterUid = centerUid,
                                Name = "",
                                Address = address,
                                Townid = Guid.Empty,
                                is_active = true

                                // Will use mapping table instead
                            };
                            centersToUpsert.Add(newCenter);
                            existingCenters[centerKey] = newCenter;
                        }
                    }

                    // Create Town-CSC Mapping
                    var mappingKey = $"{townId}_{centerId}";
                    lock (mappingLock)
                    {
                        if (!existingMappings.ContainsKey(mappingKey))
                        {
                            var newMapping = new TownCscMapping
                            {
                                Id = Guid.NewGuid(),
                                Townid = townId,
                                Cscid = centerId
                            };
                            townCscMappingsToCreate.Add(newMapping);
                            existingMappings[mappingKey] = newMapping;
                        }
                    }

                }
                catch (Exception ex)
                {
                    errors.Add(new ExcelRowErrorDto
                    {
                        RowNumber = rowNum,
                        ErrorMessage = $"Error processing row: {ex.Message}",
                        RowData = ExtractRowData(worksheet, rowNum, columnMap)
                    });
                }
            });
        });

        // Save to database in a single transaction
        if (zonesToUpsert.Any() || districtsToUpsert.Any() || constituenciesToUpsert.Any() || boothsToUpsert.Any() || townsToUpsert.Any() || centersToUpsert.Any() || townCscMappingsToCreate.Any())
        {
            using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                // Upsert zones
                var uniqueZones = zonesToUpsert.GroupBy(z => z.Name.ToLower()).Select(g => g.First()).ToList();
                foreach (var zone in uniqueZones)
                {
                    if (context.Entry(zone).State == Microsoft.EntityFrameworkCore.EntityState.Detached)
                    {
                        context.Zones.Add(zone);
                    }
                    else
                    {
                        context.Zones.Update(zone);
                    }
                }
                await context.SaveChangesAsync();

                // Upsert districts
                var uniqueDistricts = districtsToUpsert.GroupBy(d => $"{d.Name.ToLower()}_{d.Zoneid}").Select(g => g.First()).ToList();

                // Get current max district count to generate sequential district_id
                var currentDistrictCount = await context.Districts.CountAsync();
                var districtIdCounter = currentDistrictCount + 1;

                foreach (var district in uniqueDistricts)
                {
                    if (context.Entry(district).State == Microsoft.EntityFrameworkCore.EntityState.Detached)
                    {
                        // New district - assign district_id
                        district.DistrictId = districtIdCounter.ToString("D2"); // Format as "01", "02", etc.
                        context.Districts.Add(district);
                        districtIdCounter++;
                    }
                    else
                    {
                        // Existing district - keep existing district_id or assign if null
                        if (string.IsNullOrEmpty(district.DistrictId))
                        {
                            district.DistrictId = districtIdCounter.ToString("D2");
                            districtIdCounter++;
                        }
                        context.Districts.Update(district);
                    }
                }
                await context.SaveChangesAsync();

                // Upsert constituencies
                var uniqueConstituencies = constituenciesToUpsert.GroupBy(c => c.Number).Select(g => g.First()).ToList();
                foreach (var constituency in uniqueConstituencies)
                {
                    if (context.Entry(constituency).State == Microsoft.EntityFrameworkCore.EntityState.Detached)
                    {
                        context.Constituencies.Add(constituency);
                    }
                    else
                    {
                        context.Constituencies.Update(constituency);
                    }
                }
                await context.SaveChangesAsync();

                // Upsert booths
                var uniqueBooths = boothsToUpsert.GroupBy(b => $"{b.Number}_{b.Constituencynumber}").Select(g => g.First()).ToList();
                foreach (var booth in uniqueBooths)
                {
                    if (context.Entry(booth).State == Microsoft.EntityFrameworkCore.EntityState.Detached)
                    {
                        context.Booths.Add(booth);
                    }
                    else
                    {
                        context.Booths.Update(booth);
                    }
                }
                await context.SaveChangesAsync();

                // Upsert towns
                var uniqueTowns = townsToUpsert.GroupBy(t => $"{t.Name.ToLower()}_{t.Constituencynumber}").Select(g => g.First()).ToList();
                foreach (var town in uniqueTowns)
                {
                    if (context.Entry(town).State == Microsoft.EntityFrameworkCore.EntityState.Detached)
                    {
                        context.Towns.Add(town);
                    }
                    else
                    {
                        context.Towns.Update(town);
                    }
                }
                await context.SaveChangesAsync();

                // Upsert Centers
                var uniqueCenters = centersToUpsert
                    .Where(c => c.CenterUid != null)
                    .GroupBy(c => c.CenterUid!.ToLower())
                    .Select(g => g.First())
                    .ToList();
                foreach (var center in uniqueCenters)
                {
                    if (context.Entry(center).State == Microsoft.EntityFrameworkCore.EntityState.Detached)
                    {
                        context.Centers.Add(center);
                    }
                    else
                    {
                        context.Centers.Update(center);
                    }
                }
                await context.SaveChangesAsync();

                // Insert TownCscMappings (many-to-many relationship)
                var uniqueMappings = townCscMappingsToCreate
                    .GroupBy(m => $"{m.Townid}_{m.Cscid}")
                    .Select(g => g.First())
                    .ToList();

                foreach (var mapping in uniqueMappings)
                {
                    context.TownCscMappings.Add(mapping);
                }
                await context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                var innerException = ex.InnerException?.Message ?? ex.Message;
                _logger.LogError(ex, $"Error saving batch to database. Inner exception: {innerException}");

                // Parse error to identify problematic column
                var errorMessage = ParseDatabaseError(innerException);

                // Add all rows in this batch to errors with the database error
                foreach (var rowNum in rowNumbers)
                {
                    errors.Add(new ExcelRowErrorDto
                    {
                        RowNumber = rowNum,
                        ErrorMessage = errorMessage,
                        RowData = ExtractRowData(worksheet, rowNum, columnMap)
                    });
                }
            }
        }
    }

    private Dictionary<string, string> ExtractRowData(IXLWorksheet worksheet, int rowNum, Dictionary<string, int> columnMap)
    {
        var rowData = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var kvp in columnMap)
        {
            try
            {
                // Check if the cell exists within worksheet bounds
                var lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 0;
                var lastCol = worksheet.LastColumnUsed()?.ColumnNumber() ?? 0;
                if (rowNum <= lastRow && kvp.Value <= lastCol)
                {
                    var cellValue = worksheet.Cell(rowNum, kvp.Value).GetString().Trim();
                    rowData[kvp.Key] = cellValue;
                }
                else
                {
                    rowData[kvp.Key] = "";
                }
            }
            catch
            {
                rowData[kvp.Key] = "";
            }
        }

        return rowData;
    }

    private bool ValidateRowData(Dictionary<string, string> rowData, out string error)
    {
        error = string.Empty;

        // Required field validation
        if (string.IsNullOrWhiteSpace(rowData.GetValueOrDefault("zone")))
        {
            error = "Zone is required";
            return false;
        }

        if (string.IsNullOrWhiteSpace(rowData.GetValueOrDefault("district")))
        {
            error = "District is required";
            return false;
        }

        if (string.IsNullOrWhiteSpace(rowData.GetValueOrDefault("ac name")))
        {
            error = "AC Name is required";
            return false;
        }

        if (string.IsNullOrWhiteSpace(rowData.GetValueOrDefault("ac no")))
        {
            error = "AC No is required";
            return false;
        }

        if (string.IsNullOrWhiteSpace(rowData.GetValueOrDefault("village/ward name")))
        {
            error = "Village/Ward Name is required";
            return false;
        }

        // Set default values for optional fields
        if (string.IsNullOrWhiteSpace(rowData.GetValueOrDefault("booth no")))
        {
            rowData["booth no"] = "0";
        }

        if (string.IsNullOrWhiteSpace(rowData.GetValueOrDefault("booth locality")))
        {
            rowData["booth locality"] = "N/A";
        }

        if (string.IsNullOrWhiteSpace(rowData.GetValueOrDefault("csc id")))
        {
            rowData["csc id"] = "DEFAULT";
        }

        // Field length validation
        var zone = rowData.GetValueOrDefault("zone", "");
        if (zone.Length > 50)
        {
            error = $"Zone exceeds maximum length of 50 characters (current: {zone.Length})";
            return false;
        }

        var district = rowData.GetValueOrDefault("district", "");
        if (district.Length > 50)
        {
            error = $"District exceeds maximum length of 50 characters (current: {district.Length})";
            return false;
        }

        var acName = rowData.GetValueOrDefault("ac name", "");
        if (acName.Length > 50)
        {
            error = $"AC Name exceeds maximum length of 50 characters (current: {acName.Length})";
            return false;
        }

        var boothLocality = rowData.GetValueOrDefault("booth locality", "");
        if (boothLocality.Length > 200)
        {
            error = $"Booth Locality exceeds maximum length of 200 characters (current: {boothLocality.Length})";
            return false;
        }

        var villageWardName = rowData.GetValueOrDefault("village/ward name", "");
        if (villageWardName.Length > 50)
        {
            error = $"Village/Ward Name exceeds maximum length of 50 characters (current: {villageWardName.Length})";
            return false;
        }

        var kioskAddress = rowData.GetValueOrDefault("kiosk address", "");
        if (kioskAddress.Length > 500)
        {
            error = $"Kiosk Address exceeds maximum length of 500 characters (current: {kioskAddress.Length})";
            return false;
        }

        var kioskAddressVillage = rowData.GetValueOrDefault("kiosk address village", "");
        if (kioskAddressVillage.Length > 500)
        {
            error = $"Kiosk Address Village exceeds maximum length of 500 characters (current: {kioskAddressVillage.Length})";
            return false;
        }

        return true;
    }

    private string ParseDatabaseError(string errorMessage)
    {
        // Parse PostgreSQL error codes and messages
        if (errorMessage.Contains("22001") || errorMessage.Contains("value too long"))
        {
            // Try to extract column name from error message
            var columnPattern = System.Text.RegularExpressions.Regex.Match(errorMessage, @"column ""(\w+)""");
            if (columnPattern.Success)
            {
                var columnName = columnPattern.Groups[1].Value;
                return $"Database error: Value too long for column '{columnName}'. Please check the data length for this field.";
            }

            // Check for specific character varying length
            var lengthPattern = System.Text.RegularExpressions.Regex.Match(errorMessage, @"character varying\((\d+)\)");
            if (lengthPattern.Success)
            {
                var maxLength = lengthPattern.Groups[1].Value;
                return $"Database error: Value exceeds maximum length of {maxLength} characters. Please check Zone, District, AC Name, Booth Locality, or Village/Ward Name fields.";
            }

            return "Database error: One or more fields exceed the maximum allowed length. Common limits: 50 characters for most names, 500 for addresses.";
        }

        if (errorMessage.Contains("23505") || errorMessage.Contains("duplicate key"))
        {
            return "Database error: Duplicate entry found. This record already exists.";
        }

        if (errorMessage.Contains("23503") || errorMessage.Contains("foreign key"))
        {
            return "Database error: Referenced record not found. Please ensure all related data exists.";
        }

        if (errorMessage.Contains("23502") || errorMessage.Contains("not null"))
        {
            var columnPattern = System.Text.RegularExpressions.Regex.Match(errorMessage, @"column ""(\w+)""");
            if (columnPattern.Success)
            {
                var columnName = columnPattern.Groups[1].Value;
                return $"Database error: Column '{columnName}' cannot be null.";
            }
            return "Database error: A required field is missing.";
        }

        return $"Database error: {errorMessage}";
    }

    private byte[] GenerateErrorExcel(List<ExcelRowErrorDto> errors, Dictionary<string, int> columnMap)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Errors");

        // Add headers with Error Column
        worksheet.Cell(1, 1).Value = "Row Number";
        worksheet.Cell(1, 2).Value = "Error Message";
        worksheet.Cell(1, 3).Value = "Error Column";

        var col = 4;
        var orderedColumns = columnMap.OrderBy(kvp => kvp.Value).Select(kvp => kvp.Key).ToList();
        foreach (var columnName in orderedColumns)
        {
            worksheet.Cell(1, col).Value = columnName;
            col++;
        }

        // Add error data
        var row = 2;
        foreach (var error in errors.OrderBy(e => e.RowNumber))
        {
            worksheet.Cell(row, 1).Value = error.RowNumber;
            worksheet.Cell(row, 2).Value = error.ErrorMessage;

            // Extract column name from error message if possible
            var errorColumn = ExtractColumnNameFromError(error.ErrorMessage);
            worksheet.Cell(row, 3).Value = errorColumn;

            col = 4;
            foreach (var columnName in orderedColumns)
            {
                worksheet.Cell(row, col).Value = error.RowData.GetValueOrDefault(columnName, "");
                col++;
            }
            row++;
        }

        // Auto-fit columns
        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private string ExtractColumnNameFromError(string errorMessage)
    {
        // Try to extract column/field name from error message
        var patterns = new[]
        {
            @"column '([\w\s]+)'",
            @"'([\w\s/]+)' exceeds",
            @"'([\w\s/]+)' is required",
            @"Invalid ([\w\s/]+):",
            @"for column '([\w\s/]+)'"
        };

        foreach (var pattern in patterns)
        {
            var match = System.Text.RegularExpressions.Regex.Match(errorMessage, pattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (match.Success && match.Groups.Count > 1)
            {
                return match.Groups[1].Value;
            }
        }

        return "";
    }
}
