using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Panjab_HCB.DTOs;
using Panjab_HCB.Services;

namespace Panjab_HCB.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ExcelUploadController : ControllerBase
{
    private readonly ExcelUploadService _excelUploadService;
    private readonly ILogger<ExcelUploadController> _logger;

    public ExcelUploadController(ExcelUploadService excelUploadService, ILogger<ExcelUploadController> logger)
    {
        _excelUploadService = excelUploadService;
        _logger = logger;
    }

    /// <summary>
    /// Upload Excel file with Zone, District, Constituency, Booth, Town, and CSC data
    /// </summary>
    /// <param name="file">Excel file (.xlsx)</param>
    /// <returns>Upload result with success/error information</returns>
    [HttpPost("upload")]
    [RequestSizeLimit(100_000_000)]
    public async Task<IActionResult> UploadExcel(IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { success = false, message = "No file uploaded" });
            }

            if (!file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { success = false, message = "Only .xlsx files are supported" });
            }

            _logger.LogInformation($"Processing Excel file: {file.FileName}, Size: {file.Length} bytes");

            using var stream = file.OpenReadStream();
            var result = await _excelUploadService.ProcessExcelFileAsync(stream);

            if (!result.Success && result.ErrorExcelFile == null)
            {
                return BadRequest(new 
                { 
                    success = result.Success, 
                    message = result.Message,
                    totalRows = result.TotalRows,
                    successfulRows = result.SuccessfulRows,
                    failedRows = result.FailedRows
                });
            }

            if (result.ErrorExcelFile != null)
            {
                // Return JSON response with base64 encoded error file
                return Ok(new
                {
                    success = result.Success,
                    message = result.Message,
                    totalRows = result.TotalRows,
                    successfulRows = result.SuccessfulRows,
                    failedRows = result.FailedRows,
                    errorFile = Convert.ToBase64String(result.ErrorExcelFile),
                    errorFileName = $"Errors_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                });
            }

            return Ok(new 
            { 
                success = result.Success, 
                message = result.Message,
                totalRows = result.TotalRows,
                successfulRows = result.SuccessfulRows,
                failedRows = result.FailedRows
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading Excel file");
            return StatusCode(500, new 
            { 
                success = false, 
                message = $"Internal server error: {ex.Message}" 
            });
        }
    }

    /// <summary>
    /// Download error Excel file separately if needed
    /// </summary>
    [HttpPost("upload-with-file")]
    [RequestSizeLimit(100_000_000)]
    public async Task<IActionResult> UploadExcelWithErrorFile(IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { success = false, message = "No file uploaded" });
            }

            if (!file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { success = false, message = "Only .xlsx files are supported" });
            }

            _logger.LogInformation($"Processing Excel file: {file.FileName}, Size: {file.Length} bytes");

            using var stream = file.OpenReadStream();
            var result = await _excelUploadService.ProcessExcelFileAsync(stream);

            if (result.ErrorExcelFile != null)
            {
                // Return error Excel file as downloadable file
                return File(
                    result.ErrorExcelFile,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"Errors_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                );
            }

            return Ok(new 
            { 
                success = result.Success, 
                message = result.Message,
                totalRows = result.TotalRows,
                successfulRows = result.SuccessfulRows,
                failedRows = result.FailedRows
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading Excel file");
            return StatusCode(500, new 
            { 
                success = false, 
                message = $"Internal server error: {ex.Message}" 
            });
        }
    }
}
