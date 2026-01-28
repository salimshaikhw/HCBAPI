using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Panjab_HCB.Models;

public partial class Center
{
    public Guid Id { get; set; }

    public string? CenterUid { get; set; }

    [MaxLength(500)]
    public string? Name { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }
    public Guid Townid { get; set; }
    public Boolean is_active { get; set; }

    // Navigation property for many-to-many relationship with Towns
    public virtual ICollection<TownCscMapping>? TownCscMappings { get; set; }
}
