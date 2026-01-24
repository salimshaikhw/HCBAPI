using System;
using System.Collections.Generic;

namespace Panjab_HCB.Models;

public partial class Booth
{
    public Guid Id { get; set; }

    public int Number { get; set; }

    public string Name { get; set; } = null!;

    public int Constituencynumber { get; set; }

    public int Blocknumber { get; set; }
}
