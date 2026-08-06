using System.ComponentModel.DataAnnotations;

namespace MVC.Auth.Models
{
    public class ResetPasswordViewModel
    {
        // carried over from the ForgotPassword step so we know which account to update
        [Required]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        // must match NewPassword, enforced client + server side
        [Required, DataType(DataType.Password), Compare(nameof(NewPassword))]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}