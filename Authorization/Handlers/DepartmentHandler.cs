using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using SecureVault.Authorization.Requirements;
using SecureVault.Models;

namespace SecureVault.Authorization.Handlers
{
    // Handler = actual logic — requirement kaise check hogi?
    public class DepartmentHandler : AuthorizationHandler<DepartmentRequirement>
    {
        private readonly UserManager<AppUser> _userManager;

        public DepartmentHandler(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            DepartmentRequirement requirement)
        {
            // Current logged-in user fetch karo
            var user = await _userManager.GetUserAsync(context.User);

            if (user == null)
            {
                context.Fail(); // User nahi mila → deny
                return;
            }

            // Check karo — user ka department match karta hai?
            if (user.Department == requirement.Department)
            {
                context.Succeed(requirement); // ✅ Allow
            }
            else
            {
                context.Fail(); // ❌ Deny
            }
        }
    }
}