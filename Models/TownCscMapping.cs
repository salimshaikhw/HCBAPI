using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Panjab_HCB.Models;

public partial class TownCscMapping
{
    public Guid Id { get; set; }

    public Guid Townid { get; set; }

    public Guid Cscid { get; set; }

    // Navigation properties
    [ForeignKey("Townid")]
    public virtual Town? Town { get; set; }
    
    [ForeignKey("Cscid")]
    public virtual Center? Center { get; set; }
}
