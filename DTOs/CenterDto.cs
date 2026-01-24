namespace Panjab_HCB.DTOs;

public class CenterDto
{
    public Guid Id { get; set; }
    public string? CenterUid { get; set; }
    public string? Name { get; set; }
    public string? Address { get; set; }
    public Guid Townid { get; set; }
}

public class CreateCenterDto
{
    public string? Name { get; set; }
    public string? Address { get; set; }
    public Guid Townid { get; set; }
    public string? CenterUid { get; set; }
}

public class UpdateCenterDto
{
    public string? Name { get; set; }
    public string? Address { get; set; }
    public Guid Townid { get; set; }
    public string? CenterUid { get; set; }
}
