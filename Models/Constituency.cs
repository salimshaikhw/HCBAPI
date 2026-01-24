using System;
using System.Collections.Generic;

namespace Panjab_HCB.Models;

public partial class Constituency
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public int Number { get; set; }

    public Guid Zoneid { get; set; }

    public Guid Districtid { get; set; }
}
