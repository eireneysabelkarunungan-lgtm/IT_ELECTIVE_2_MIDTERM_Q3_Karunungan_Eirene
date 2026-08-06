using System.ComponentModel.DataAnnotations;

namespace MVC.Auth.Models
{
    public class ChangePasswordViewModel
    {
        // must match the user's existing password before the change is allowed
        [Required, DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), Compare(nameof(NewPassword))]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }
}