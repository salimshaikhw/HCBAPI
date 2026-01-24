using System;
using System.Collections.Generic;

namespace Panjab_HCB.Models;

public partial class Karyakartum
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;
    public string? Assignedtownid { get; set; }
    public string? Email { get; set; }
    public string? Mobilenumber { get; set; }
}
