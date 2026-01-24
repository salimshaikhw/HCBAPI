namespace Panjab_HCB.DTOs;

public class ZoneDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
}

public class CreateZoneDto
{
    public string Name { get; set; } = null!;
}

public class UpdateZoneDto
{
    public string Name { get; set; } = null!;
}
