using System.ComponentModel.DataAnnotations;

namespace Panjab_HCB.DTOs;

public class SignupRequest
{
    [Required] public string Cscid { get; set; } = default!;
    [Required, RegularExpression(@"^\d{10,12}$")] public string Mobileno { get; set; } = default!;
    [Required, MinLength(4)] public string Pwd { get; set; } = default!;
}

public class LoginRequest
{
    [Required] public string Userid { get; set; } = default!; // cscid (== loginid)
    [Required] public string Pwd { get; set; } = default!;
}