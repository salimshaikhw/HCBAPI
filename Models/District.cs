using System;
using System.Collections.Generic;

namespace Panjab_HCB.Models;

public partial class District
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;
    
    public string? DistrictId { get; set; }
    
    public Guid Zoneid { get; set; }

    public virtual Zone? Zone { get; set; }
}
