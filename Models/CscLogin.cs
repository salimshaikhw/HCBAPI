using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Panjab_HCB.Models;

[Table("csclogin", Schema = "public")]
public class CscLogin
{
    [Key]
    [Column("cscid"), MaxLength(100)]
    public string CscId { get; set; } = default!;

    [Column("mobileno"), MaxLength(12)]
    public string? MobileNo { get; set; }

    [Column("loginid"), MaxLength(100)]
    public string? LoginId { get; set; }

    [Column("password"), MaxLength(100)]
    public string Password { get; set; } = default!;

    [Column("isactive")]
    public bool IsActive { get; set; } = true;

    [Column("isfirsttimeuser")]
    public bool IsFirstTimeUser { get; set; } = true;
}