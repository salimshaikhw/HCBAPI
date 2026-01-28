using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Panjab_HCB.Data;
using Panjab_HCB.Models;

namespace Panjab_HCB.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ReportsController> _logger;

        public ReportsController(ApplicationDbContext context, ILogger<ReportsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Generic method to get all bookings with comprehensive filtering options and pagination
        /// </summary>
        [HttpGet("AllBookings")]
        public async Task<ActionResult<object>> GetAllBookings(
            [FromQuery] Guid? zoneId = null,
            [FromQuery] Guid? districtId = null,
            [FromQuery] int? constituencyNumber = null,
            [FromQuery] int? boothNumber = null,
            [FromQuery] Guid? townId = null,
            [FromQuery] Guid? centerId = null,
            [FromQuery] string? karyakartaName = null,
            [FromQuery] Guid? karyakartaId = null,
            [FromQuery] string? timePeriod = null,
            [FromQuery] string? startDate = null,
            [FromQuery] string? endDate = null,
            [FromQuery] string? status = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 100)
        {
            try
            {
                // Validate and sanitize pagination parameters
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 100;
                if (pageSize > 1000) pageSize = 1000; // Max limit to prevent abuse

                // Build the base query with all joins - use only actual foreign key values for joins
                var query = from b in _context.Bookings
                            join k in _context.Karyakarta on b.Bookedby equals k.Id into karyakartaGroup
                            from k in karyakartaGroup.DefaultIfEmpty()
                            join f in _context.Families on b.Familyuid equals f.Familyuid into familyGroup
                            from f in familyGroup.DefaultIfEmpty()
                            join fm in _context.Familymembers on b.Familymemberuid equals fm.Familymemberuid into memberGroup
                            from fm in memberGroup.DefaultIfEmpty()
                            join c in _context.Centers on b.Cscid equals c.Id into centerGroup
                            from c in centerGroup.DefaultIfEmpty()
                            join t in _context.Towns on b.Townid equals t.Id into townGroup
                            from t in townGroup.DefaultIfEmpty()
                            join cons in _context.Constituencies on t.Constituencynumber equals cons.Number into consGroup
                            from cons in consGroup.DefaultIfEmpty()
                            join d in _context.Districts on cons.Districtid equals d.Id into districtGroup
                            from d in districtGroup.DefaultIfEmpty()
                            join z in _context.Zones on d.Zoneid equals z.Id into zoneGroup
                            from z in zoneGroup.DefaultIfEmpty()
                            select new { b, k, f, fm, c, t, cons, d, z };

                // Apply filters

                // Zone filter
                if (zoneId.HasValue)
                    query = query.Where(x => x.z != null && x.z.Id == zoneId.Value);

                // District filter
                if (districtId.HasValue)
                    query = query.Where(x => x.d != null && x.d.Id == districtId.Value);

                // Constituency filter
                if (constituencyNumber.HasValue)
                    query = query.Where(x => x.t != null && x.t.Constituencynumber == constituencyNumber.Value);

                // Booth filter (filter by booth number in constituency)
                if (boothNumber.HasValue)
                {
                    var boothConstituencies = await _context.Booths
                        .Where(booth => booth.Number == boothNumber.Value)
                        .Select(booth => booth.Constituencynumber)
                        .Distinct()
                        .ToListAsync();

                    if (boothConstituencies.Any())
                    {
                        query = query.Where(x => boothConstituencies.Contains(x.b.Constituencynumber));
                    }
                }

                // Town filter
                if (townId.HasValue)
                    query = query.Where(x => x.b.Townid == townId.Value);

                // Center filter
                if (centerId.HasValue)
                    query = query.Where(x => x.b.Cscid == centerId.Value);

                // Karyakarta ID filter
                if (karyakartaId.HasValue)
                    query = query.Where(x => x.b.Bookedby == karyakartaId.Value);

                // Karyakarta Name filter (partial match, case-insensitive)
                if (!string.IsNullOrEmpty(karyakartaName))
                    query = query.Where(x => x.k != null && x.k.Name.ToLower().Contains(karyakartaName.ToLower()));

                // Status filter
                if (!string.IsNullOrEmpty(status))
                    query = query.Where(x => x.b.Bookingstatus == status);

                // Time period filters
                DateOnly? calculatedStartDate = null;
                DateOnly? calculatedEndDate = null;

                // Parse custom date strings (dd/MM/yyyy format)
                if (!string.IsNullOrEmpty(startDate))
                {
                    if (DateOnly.TryParseExact(startDate, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out var parsedStart))
                    {
                        calculatedStartDate = parsedStart;
                    }
                    else
                    {
                        return BadRequest(new { message = "Invalid startDate format. Use dd/MM/yyyy (e.g., 15/01/2026)" });
                    }
                }

                if (!string.IsNullOrEmpty(endDate))
                {
                    if (DateOnly.TryParseExact(endDate, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out var parsedEnd))
                    {
                        calculatedEndDate = parsedEnd;
                    }
                    else
                    {
                        return BadRequest(new { message = "Invalid endDate format. Use dd/MM/yyyy (e.g., 20/01/2026)" });
                    }
                }

                if (!string.IsNullOrEmpty(timePeriod))
                {
                    var today = DateOnly.FromDateTime(DateTime.Now);
                    switch (timePeriod.ToLower())
                    {
                        case "lastweek":
                            calculatedStartDate = today.AddDays(-7);
                            calculatedEndDate = today;
                            break;
                        case "last2weeks":
                            calculatedStartDate = today.AddDays(-14);
                            calculatedEndDate = today;
                            break;
                        case "lastmonth":
                            calculatedStartDate = today.AddMonths(-1);
                            calculatedEndDate = today;
                            break;
                    }
                }

                // Apply date filters
                if (calculatedStartDate.HasValue)
                    query = query.Where(x => x.b.Bookingdate >= calculatedStartDate.Value);

                if (calculatedEndDate.HasValue)
                    query = query.Where(x => x.b.Bookingdate <= calculatedEndDate.Value);

                // **FIX: Get total count of DISTINCT booking IDs to avoid counting cartesian product duplicates**
                var totalBookings = await query.Select(x => x.b.Id).Distinct().CountAsync();

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalBookings / (double)pageSize);

                // Apply ordering (REQUIRED for consistent pagination)
                var orderedQuery = query.OrderByDescending(x => x.b.Bookingdate).ThenByDescending(x => x.b.Id);

                // **FIX: Apply pagination using DISTINCT booking IDs**
                var distinctBookingIds = await orderedQuery
                    .Select(x => x.b.Id)
                    .Distinct()
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                // Get the full booking details for the paginated IDs
                var bookingsRaw = await query
                    .Where(x => distinctBookingIds.Contains(x.b.Id))
                    .ToListAsync();

                // Now group and select first in memory (EF Core can't translate GroupBy/FirstOrDefault)
                var bookings = bookingsRaw
                    .GroupBy(x => x.b.Id)
                    .Select(g => g.FirstOrDefault())
                    .Select(x => new
                    {
                        cscName = x.c != null ? x.c.Address : "N/A",
                        youthClubCor_Name = x.k != null ? x.k.Name : "N/A",
                        youthClubCor_Con = x.k != null ? x.k.Mobilenumber ?? "N/A" : "N/A",
                        familyUID = x.b.Familyuid,
                        memberUID = x.b.Familymemberuid,
                        vcardID = x.fm != null ? x.fm.Voterid : "N/A",
                        name = x.fm != null ? x.fm.Name : "N/A",
                        address = "",
                        age = x.fm != null ? x.fm.Age : 0,
                        gender = x.fm != null ? x.fm.Gender : "N/A",
                        minor = x.fm != null ? (x.fm.Isminor ? "Yes" : "No") : "N/A",
                        contactNumber = x.f != null ? x.f.Contactnumber : "N/A",
                        familyHead = x.f != null ? x.f.Familyheadname : "N/A",
                        createdAt = x.b.Bookingdate.ToString("dd/MM/yyyy"),
                        appointmentDate = x.b.Appointmentdate.ToString("dd/MM/yyyy"),
                        status = x.b.Bookingstatus,

                        // Additional fields for filtering context
                        zoneName = x.z != null ? x.z.Name : "N/A",
                        districtName = x.d != null ? x.d.Name : "N/A",
                        constituencyNumber = x.t != null ? x.t.Constituencynumber : 0,
                        constituencyName = x.cons != null ? x.cons.Name : "N/A",
                        townName = x.t != null ? x.t.Name : "N/A",
                        bookingId = x.b.Id,
                        acknowledgementNumber = x.b.AcknowledgementNumber
                    })
                    .ToList();

                var summary = new
                {
                    totalBookings = totalBookings,
                    currentPage = page,
                    pageSize = pageSize,
                    totalPages = totalPages,
                    filterApplied = new
                    {
                        zone = zoneId.HasValue,
                        district = districtId.HasValue,
                        constituency = constituencyNumber.HasValue,
                        booth = boothNumber.HasValue,
                        town = townId.HasValue,
                        center = centerId.HasValue,
                        karyakarta = karyakartaId.HasValue || !string.IsNullOrEmpty(karyakartaName),
                        timePeriod = !string.IsNullOrEmpty(timePeriod) || calculatedStartDate.HasValue || calculatedEndDate.HasValue,
                        status = !string.IsNullOrEmpty(status)
                    },
                    dateRange = new
                    {
                        startDate = calculatedStartDate?.ToString("dd/MM/yyyy"),
                        endDate = calculatedEndDate?.ToString("dd/MM/yyyy")
                    },
                    bookings = bookings
                };

                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving bookings");
                return StatusCode(500, new { message = "Error retrieving bookings", error = ex.Message });
            }
        }

        /// <summary>
        /// Download all bookings as Excel file with comprehensive filtering options
        /// Limited to 50,000 records to prevent timeout
        /// </summary>
        [HttpGet("DownloadExcel")]
        public async Task<IActionResult> DownloadExcel(
            [FromQuery] Guid? zoneId = null,
            [FromQuery] Guid? districtId = null,
            [FromQuery] int? constituencyNumber = null,
            [FromQuery] int? boothNumber = null,
            [FromQuery] Guid? townId = null,
            [FromQuery] Guid? centerId = null,
            [FromQuery] string? karyakartaName = null,
            [FromQuery] Guid? karyakartaId = null,
            [FromQuery] string? timePeriod = null,
            [FromQuery] string? startDate = null,
            [FromQuery] string? endDate = null,
            [FromQuery] string? status = null,
            [FromQuery] int maxRecords = 200000)
        {
            try
            {
                _logger.LogInformation($"DownloadExcel called with startDate={startDate}, endDate={endDate}, timePeriod={timePeriod}");
                // If maxRecords is 0 or negative, export all records
                if (maxRecords <= 0) maxRecords = int.MaxValue;
                // Otherwise, still enforce a hard upper limit for safety (optional, can remove if not needed)
                if (maxRecords > 10000000) maxRecords = 10000000;

                // Build the base query with all joins (same as GetAllBookings)
                var query = from b in _context.Bookings
                            join k in _context.Karyakarta on b.Bookedby equals k.Id into karyakartaGroup
                            from k in karyakartaGroup.DefaultIfEmpty()
                            join f in _context.Families on b.Familyuid equals f.Familyuid into familyGroup
                            from f in familyGroup.DefaultIfEmpty()
                            join fm in _context.Familymembers on b.Familymemberuid equals fm.Familymemberuid into memberGroup
                            from fm in memberGroup.DefaultIfEmpty()
                            join c in _context.Centers on b.Cscid equals c.Id into centerGroup
                            from c in centerGroup.DefaultIfEmpty()
                            join t in _context.Towns on b.Townid equals t.Id into townGroup
                            from t in townGroup.DefaultIfEmpty()
                            join cons in _context.Constituencies on t.Constituencynumber equals cons.Number into consGroup
                            from cons in consGroup.DefaultIfEmpty()
                            join d in _context.Districts on cons.Districtid equals d.Id into districtGroup
                            from d in districtGroup.DefaultIfEmpty()
                            join z in _context.Zones on d.Zoneid equals z.Id into zoneGroup
                            from z in zoneGroup.DefaultIfEmpty()
                            select new { b, k, f, fm, c, t, cons, d, z };

                // Apply filters (same logic as GetAllBookings)
                if (zoneId.HasValue)
                    query = query.Where(x => x.z != null && x.z.Id == zoneId.Value);

                if (districtId.HasValue)
                    query = query.Where(x => x.d != null && x.d.Id == districtId.Value);

                if (constituencyNumber.HasValue)
                    query = query.Where(x => x.t != null && x.t.Constituencynumber == constituencyNumber.Value);

                if (boothNumber.HasValue)
                {
                    var boothConstituencies = await _context.Booths
                        .Where(booth => booth.Number == boothNumber.Value)
                        .Select(booth => booth.Constituencynumber)
                        .Distinct()
                        .ToListAsync();

                    if (boothConstituencies.Any())
                    {
                        query = query.Where(x => boothConstituencies.Contains(x.b.Constituencynumber));
                    }
                }

                if (townId.HasValue)
                    query = query.Where(x => x.b.Townid == townId.Value);

                if (centerId.HasValue)
                    query = query.Where(x => x.b.Cscid == centerId.Value);

                if (karyakartaId.HasValue)
                    query = query.Where(x => x.b.Bookedby == karyakartaId.Value);

                if (!string.IsNullOrEmpty(karyakartaName))
                    query = query.Where(x => x.k != null && x.k.Name.ToLower().Contains(karyakartaName.ToLower()));

                if (!string.IsNullOrEmpty(status))
                    query = query.Where(x => x.b.Bookingstatus == status);

                // Time period filters
                DateOnly? calculatedStartDate = null;
                DateOnly? calculatedEndDate = null;

                if (!string.IsNullOrEmpty(startDate))
                {
                    if (DateOnly.TryParseExact(startDate, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out var parsedStart))
                    {
                        calculatedStartDate = parsedStart;
                        _logger.LogInformation($"Parsed startDate: {parsedStart}");
                    }
                    else
                    {
                        _logger.LogWarning($"Invalid startDate format: {startDate}");
                        return BadRequest(new { message = "Invalid startDate format. Use dd/MM/yyyy (e.g., 15/01/2026)" });
                    }
                }

                if (!string.IsNullOrEmpty(endDate))
                {
                    if (DateOnly.TryParseExact(endDate, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out var parsedEnd))
                    {
                        calculatedEndDate = parsedEnd;
                        _logger.LogInformation($"Parsed endDate: {parsedEnd}");
                    }
                    else
                    {
                        _logger.LogWarning($"Invalid endDate format: {endDate}");
                        return BadRequest(new { message = "Invalid endDate format. Use dd/MM/yyyy (e.g., 20/01/2026)" });
                    }
                }

                if (!string.IsNullOrEmpty(timePeriod))
                {
                    var today = DateOnly.FromDateTime(DateTime.Now);
                    switch (timePeriod.ToLower())
                    {
                        case "lastweek":
                            calculatedStartDate = today.AddDays(-7);
                            calculatedEndDate = today;
                            break;
                        case "last2weeks":
                            calculatedStartDate = today.AddDays(-14);
                            calculatedEndDate = today;
                            break;
                        case "lastmonth":
                            calculatedStartDate = today.AddMonths(-1);
                            calculatedEndDate = today;
                            break;
                    }
                }

                // Apply date filters
                if (calculatedStartDate.HasValue)
                {
                    _logger.LogInformation($"Applying filter: Bookingdate >= {calculatedStartDate.Value}");
                    query = query.Where(x => x.b.Bookingdate >= calculatedStartDate.Value);
                }

                if (calculatedEndDate.HasValue)
                {
                    _logger.LogInformation($"Applying filter: Bookingdate <= {calculatedEndDate.Value}");
                    query = query.Where(x => x.b.Bookingdate <= calculatedEndDate.Value);
                }

                // Execute query and get bookings (LIMITED to maxRecords)
                // Get distinct booking IDs after filtering (like AllBookings)
                var distinctBookingIds = await query
                    .Where(x => x.b != null && x.f != null && x.fm != null)
                    .OrderByDescending(x => x.b.Bookingdate)
                    .ThenByDescending(x => x.b.Id)
                    .Select(x => x.b.Id)
                    .Distinct()
                    .Take(maxRecords)
                    .ToListAsync();

                // Fetch only those bookings
                var bookingsRaw = await query
                    .Where(x => distinctBookingIds.Contains(x.b.Id))
                    .ToListAsync();

                // Group and select first for each booking ID
                var bookings = bookingsRaw
                    .GroupBy(x => x.b.Id)
                    .Select(g => g.FirstOrDefault())
                    .Select(x => new
                    {
                        Zone = x.z != null ? x.z.Name : "N/A",
                        District = x.d != null ? x.d.Name : "N/A",
                        ConstituencyNumber = x.t != null ? x.t.Constituencynumber : 0,
                        ConstituencyName = x.cons != null ? x.cons.Name : "N/A",
                        VillageWardName = x.t != null ? x.t.Name : "N/A",
                        BoothNo = 0,
                        CSCId = x.c != null ? x.c.CenterUid : "N/A",
                        CSCName = x.c != null ? x.c.Address : "N/A",
                        YouthClubCorName = x.k != null ? x.k.Name : "N/A",
                        YouthClubCorCon = x.k != null ? x.k.Mobilenumber ?? "N/A" : "N/A",
                        FamilyUID = x.b.Familyuid,
                        MemberUID = x.b.Familymemberuid,
                        VcardID = x.fm != null ? x.fm.Voterid : "N/A",
                        Name = x.fm != null ? x.fm.Name : "N/A",
                        Address = "",
                        Age = x.fm != null ? x.fm.Age : 0,
                        Gender = x.fm != null ? x.fm.Gender : "N/A",
                        Minor = x.fm != null ? (x.fm.Isminor ? "Yes" : "No") : "N/A",
                        ContactNumber = x.f != null ? x.f.Contactnumber : "N/A",
                        FamilyHead = x.f != null ? x.f.Familyheadname : "N/A",
                        CreatedAt = x.b.Bookingdate.ToString("dd/MM/yyyy"),
                        AppointmentDate = x.b.Appointmentdate.ToString("dd/MM/yyyy"),
                        Status = x.b.Bookingstatus,
                        BookingdateRaw = x.b.Bookingdate
                    })
                    .ToList();
                _logger.LogInformation($"First 5 BookingdateRaw values: {string.Join(", ", bookings.Take(5).Select(b => b.BookingdateRaw))}");

                // Create Excel workbook using ClosedXML
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Bookings Report");

                    // Define headers (matching the attached image columns)
                    var headers = new[]
                    {
                        "Zone", "District", "Constituency Number", "Constituency Name",
                        "Village/Ward Name", "Booth No.", "CSC Name","CSC ID",
                        "YouthClubCor_Name", "YouthClubCor_Con", "FamilyUID",
                        "MemberUID", "VcardID", "Name", "Address",
                        "Age", "Gender", "Minor", "ContactNumber",
                        "FamilyHead", "CreatedAt", "AppointmentDate", "Status"
                    };

                    // Add headers with styling
                    for (int i = 0; i < headers.Length; i++)
                    {
                        var cell = worksheet.Cell(1, i + 1);
                        cell.Value = headers[i];
                        cell.Style.Font.Bold = true;
                        cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                    }

                    // Add data rows
                    int row = 2;
                    foreach (var booking in bookings)
                    {
                        worksheet.Cell(row, 1).Value = booking.Zone;
                        worksheet.Cell(row, 2).Value = booking.District;
                        worksheet.Cell(row, 3).Value = booking.ConstituencyNumber;
                        worksheet.Cell(row, 4).Value = booking.ConstituencyName;
                        worksheet.Cell(row, 5).Value = booking.VillageWardName;
                        worksheet.Cell(row, 6).Value = booking.BoothNo;
                        worksheet.Cell(row, 7).Value = booking.CSCName;
                        worksheet.Cell(row, 8).Value = booking.CSCId;             // <-- Added this
                        worksheet.Cell(row, 9).Value = booking.YouthClubCorName;
                        worksheet.Cell(row, 10).Value = booking.YouthClubCorCon;
                        worksheet.Cell(row, 11).Value = booking.FamilyUID;
                        worksheet.Cell(row, 12).Value = booking.MemberUID;
                        worksheet.Cell(row, 13).Value = booking.VcardID;
                        worksheet.Cell(row, 14).Value = booking.Name;
                        worksheet.Cell(row, 15).Value = booking.Address;
                        worksheet.Cell(row, 16).Value = booking.Age;
                        worksheet.Cell(row, 17).Value = booking.Gender;
                        worksheet.Cell(row, 18).Value = booking.Minor;
                        worksheet.Cell(row, 19).Value = booking.ContactNumber;
                        worksheet.Cell(row, 20).Value = booking.FamilyHead;
                        worksheet.Cell(row, 21).Value = booking.CreatedAt;
                        worksheet.Cell(row, 22).Value = booking.AppointmentDate;
                        worksheet.Cell(row, 23).Value = booking.Status;

                        row++;
                    }

                    // Auto-fit columns
                    worksheet.Columns().AdjustToContents();

                    // Generate file
                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        var fileContents = stream.ToArray();
                        var fileName = $"Bookings_Report_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                        return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating Excel report");
                return StatusCode(500, new { message = "Error generating Excel report", error = ex.Message });
            }
        }
    }
}
