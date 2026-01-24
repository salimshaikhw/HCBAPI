namespace Panjab_HCB.DTOs;

public class ExcelUploadResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int TotalRows { get; set; }
    public int SuccessfulRows { get; set; }
    public int FailedRows { get; set; }
    public byte[]? ErrorExcelFile { get; set; }
}
