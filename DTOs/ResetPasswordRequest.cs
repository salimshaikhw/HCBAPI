using System.ComponentModel.DataAnnotations;

namespace Panjab_HCB.DTOs
{
    public class ResetPasswordRequest
    {
        [Required] public string UserId { get; set; } = default!;
        [Required] public string Token { get; set; } = default!;
        [Required, MinLength(4)] public string NewPassword { get; set; } = default!;
    }
}
