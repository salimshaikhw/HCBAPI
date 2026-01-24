namespace Panjab_HCB.DTOs;

public class DistrictDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? DistrictId { get; set; }
    public Guid Zoneid { get; set; }
}

public class CreateDistrictDto
{
    public string Name { get; set; } = null!;
    public string? DistrictId { get; set; }
    public Guid Zoneid { get; set; }
}

public class UpdateDistrictDto
{
    public string Name { get; set; } = null!;
    public string? DistrictId { get; set; }
    public Guid Zoneid { get; set; }
}
