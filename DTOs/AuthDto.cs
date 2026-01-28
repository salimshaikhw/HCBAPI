using System.ComponentModel.DataAnnotations;

namespace Panjab_HCB.DTOs;

public class SignupRequest
{
    [Required] public string UserName { get; set; } = default!;
    [Required, EmailAddress] public string? Email { get; set; } // Optional, for Identity
    [Required, MinLength(4)] public string Password { get; set; } = default!;
    public string? PhoneNumber { get; set; } // Optional, for Identity
}

public class LoginRequest
{
    [Required] public string UserName { get; set; } = default!;
    [Required] public string Password { get; set; } = default!;
}