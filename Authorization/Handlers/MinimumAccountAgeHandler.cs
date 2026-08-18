using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using SecureVault.Authorization.Requirements;
using SecureVault.Models;

namespace SecureVault.Authorization.Handlers
{
    public class MinimumAccountAgeHandler
        : AuthorizationHandler<MinimumAccountAgeRequirement>
    {
        private readonly UserManager<AppUser> _userManager;

        public MinimumAccountAgeHandler(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            MinimumAccountAgeRequirement requirement)
        {
            var user = await _userManager.GetUserAsync(context.User);

            if (user == null)
            {
                context.Fail();
                return;
            }

            // Account kitne din purana hai?
            var accountAge = (DateTime.UtcNow - user.JoinedDate).Days;

            if (accountAge >= requirement.MinimumDays)
            {
                context.Succeed(requirement); // ✅ Purana account — allow
            }
            // Fail explicitly call nahi kiya — dusra handler bhi
            // chance le sakta hai (soft fail)
        }
    }
}