using Microsoft.AspNetCore.Identity;

namespace SecureVault.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public DateTime JoinedDate { get; set; } = DateTime.UtcNow;
    }
}