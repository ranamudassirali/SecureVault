using System.ComponentModel.DataAnnotations;

namespace SecureVault.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        // "Remember Me" checkbox
        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }
    }
}