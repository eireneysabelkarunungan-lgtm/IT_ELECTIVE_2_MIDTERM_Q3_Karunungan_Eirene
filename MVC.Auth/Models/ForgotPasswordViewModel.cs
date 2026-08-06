using System.ComponentModel.DataAnnotations;

namespace MVC.Auth.Models
{
    public class ForgotPasswordViewModel
    {
        // the email used to look up the account to reset
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}