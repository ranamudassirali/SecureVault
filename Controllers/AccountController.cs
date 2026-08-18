using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SecureVault.Models;
using SecureVault.Models.ViewModels;

namespace SecureVault.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        // Constructor Injection — Identity services automatically milte hain
        public AccountController(UserManager<AppUser> userManager,
                                  SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // ── REGISTER ─────────────────────────────────────────
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Naya AppUser object banao ViewModel se
            var user = new AppUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                Department = model.Department,
                EmailConfirmed = true
            };

            // UserManager se user create karo — password automatically hash hoga
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // Naye users ko default "Employee" role do
                await _userManager.AddToRoleAsync(user, "Employee");

                // Register ke baad automatically login kar do
                await _signInManager.SignInAsync(user, isPersistent: false);

                return RedirectToAction("Index", "Home");
            }

            // Agar errors hain toh ModelState mein add karo
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        // ── LOGIN ─────────────────────────────────────────────
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid) return View(model);

            // SignInManager se password check karo aur cookie set karo
            // isPersistent = RememberMe → true hoga toh browser band hone pe bhi cookie rahe
            var result = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                isPersistent: model.RememberMe,
                lockoutOnFailure: true   // 5 baar galat → account lock
            );

            if (result.Succeeded)
            {
                // returnUrl — agar koi protected page pe jaane ki koshish ki thi
                // toh login ke baad wahan wapas bhejo
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Account lock ho gaya hai. 5 minute baad try karo.");
                return View(model);
            }

            ModelState.AddModelError(string.Empty, "Email ya password galat hai.");
            return View(model);
        }

        // ── LOGOUT ───────────────────────────────────────────
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            // Cookie delete ho jati hai — user anonymous ho jata hai
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // ── ACCESS DENIED ─────────────────────────────────────
        public IActionResult AccessDenied() => View();
    }
}