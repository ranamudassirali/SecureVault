using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SecureVault.Models;

namespace SecureVault.Data
{
    // IdentityDbContext<AppUser> — yahan AppUser bataya ke
    // hamara custom user class use karo, default nahi
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Documents ki table
        public DbSet<Document> Documents { get; set; }
    }
}