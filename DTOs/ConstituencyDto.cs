namespace Panjab_HCB.DTOs;

public class ConstituencyDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public int Number { get; set; }
    public Guid Zoneid { get; set; }
    public Guid Districtid { get; set; }
    
    public string DisplayName => Number > 0 ? $"{Number} - {Name}" : Name;
}

public class CreateConstituencyDto
{
    public string Name { get; set; } = null!;
    public int Number { get; set; }
    public Guid Zoneid { get; set; }
    public Guid Districtid { get; set; }
}

public class UpdateConstituencyDto
{
    public string Name { get; set; } = null!;
    public int Number { get; set; }
    public Guid Zoneid { get; set; }
    public Guid Districtid { get; set; }
}
