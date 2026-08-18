using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SecureVault.Models;
using SecureVault.Models.ViewModels;

namespace SecureVault.Controllers
{
    // Sirf Admin access kar sakta hai — koi bhi aur nahi
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(UserManager<AppUser> userManager,
                               RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // Saare users dikhao
        public async Task<IActionResult> Index()
        {
            // Har user ke sath uska role bhi fetch karo
            var users = _userManager.Users.ToList();

            var userWithRoles = new List<UserWithRoleViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userWithRoles.Add(new UserWithRoleViewModel
                {
                    UserId = user.Id,
                    FullName = user.FullName,
                    Email = user.Email!,
                    Department = user.Department,
                    Role = roles.FirstOrDefault() ?? "No Role",
                    JoinedDate = user.JoinedDate
                });
            }

            return View(userWithRoles);
        }

        // User ka role change karo
        [HttpPost]
        public async Task<IActionResult> ChangeRole(string userId, string newRole)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            // Pehle saare purane roles hata do
            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

            // Naya role assign karo
            await _userManager.AddToRoleAsync(user, newRole);

            TempData["Success"] = $"{user.FullName} ka role '{newRole}' ho gaya!";
            return RedirectToAction("Index");
        }

        // User delete karo
        [HttpPost]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
                await _userManager.DeleteAsync(user);

            TempData["Success"] = "User delete ho gaya!";
            return RedirectToAction("Index");
        }
    }
}