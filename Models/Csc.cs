using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Panjab_HCB.Models;

[Table("csc", Schema = "public")]
public class Csc
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("cscuid")]
    public string? CscUid { get; set; }

    [Column("mobileno")]
    public string? MobileNo { get; set; }

    // Add other relevant columns as needed
}
