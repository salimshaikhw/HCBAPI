using System;
using System.Collections.Generic;

namespace Panjab_HCB.Models;

public partial class Holiday
{
    public int Id { get; set; }

    // Nullable for different holiday levels
    public Guid? Cscid { get; set; }  // Null = not center-specific

    public Guid? Townid { get; set; }  // Null = not town-specific

    public int? Constituencynumber { get; set; }  // Null = not constituency-specific

    public int? Slotid { get; set; }  // Null = not slot-specific

    public DateOnly Holidaydate { get; set; }

    public string Description { get; set; } = null!;

    public bool Isglobal { get; set; }  // true = applies everywhere
}
