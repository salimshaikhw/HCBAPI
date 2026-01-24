using System;
using System.Collections.Generic;

namespace Panjab_HCB.Models;

public partial class Town
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;
    public int Constituencynumber { get; set; }

    public int Blocknumber { get; set; }

    // Navigation property for many-to-many relationship with Centers
    public virtual ICollection<TownCscMapping>? TownCscMappings { get; set; }
}
