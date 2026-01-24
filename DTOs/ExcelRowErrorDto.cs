namespace Panjab_HCB.DTOs;

public class ExcelRowErrorDto
{
    public int RowNumber { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public Dictionary<string, string> RowData { get; set; } = new();
}
