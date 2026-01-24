using System;

namespace Panjab_HCB.DTOs;

public class TownCscMappingDto
{
    public Guid Id { get; set; }
    public Guid Townid { get; set; }
    public Guid Cscid { get; set; }
    
    // Optional: Include related entity names for display
    public string? TownName { get; set; }
    public string? CenterUid { get; set; }
}
