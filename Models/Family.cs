using System;
using System.Collections.Generic;

namespace Panjab_HCB.Models;

public partial class Family
{
    public Guid Id { get; set; }

    public string Familyuid { get; set; } = null!;
    public string Familyheadname { get; set; } = null!;

    public string Contactnumber { get; set; } = null!;

    public Guid Townid { get; set; }

    public string Voterid { get; set; } = null!;
}
