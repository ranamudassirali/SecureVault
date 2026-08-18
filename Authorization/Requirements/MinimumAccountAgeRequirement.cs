using Microsoft.AspNetCore.Authorization;

namespace SecureVault.Authorization.Requirements
{
    public class MinimumAccountAgeRequirement : IAuthorizationRequirement
    {
        public int MinimumDays { get; }

        public MinimumAccountAgeRequirement(int minimumDays)
        {
            MinimumDays = minimumDays;
        }
    }
}