using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Panjab_HCB.Models;

[Table("bookingslot")]
public partial class Bookingslot
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [MaxLength(50)]
    [Column("name")]
    public string? Name { get; set; }

    [Required]
    [Column("start_time")]
    public TimeSpan StartTime { get; set; }

    [Required]
    [Column("end_time")]
    public TimeSpan EndTime { get; set; }

    [Required]
    [Column("max_count")]
    public int MaxCount { get; set; }

    [Column("is_active")]
    public bool? IsActive { get; set; }
}
