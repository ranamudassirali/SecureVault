using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SecureVault.Controllers
{
    public class HomeController : Controller
    {
        [AllowAnonymous]
        public IActionResult Index() => View();

        [AllowAnonymous]
        public IActionResult PublicDocuments() => View();

        // Status code handler — 403, 404, 500 sab yahan aayenge
        [AllowAnonymous]
        public IActionResult StatusCode(int code)
        {
            // ViewBag mein code pass karo View ko
            ViewBag.StatusCode = code;

            ViewBag.Message = code switch
            {
                403 => "Tumhare paas is page ki permission nahi hai.",
                404 => "Ye page exist nahi karta.",
                500 => "Server mein kuch masla aa gaya.",
                _ => "Kuch galat ho gaya."
            };

            ViewBag.Emoji = code switch
            {
                403 => "🚫",
                404 => "🔍",
                500 => "💥",
                _ => "⚠️"
            };

            ViewBag.Title = code switch
            {
                403 => "Access Denied",
                404 => "Page Nahi Mila",
                500 => "Server Error",
                _ => "Error"
            };

            return View("ErrorPage");
        }

        // Unhandled exceptions ke liye
        [AllowAnonymous]
        public IActionResult Error()
        {
            ViewBag.StatusCode = 500;
            ViewBag.Message = "Server mein unexpected masla aa gaya.";
            ViewBag.Emoji = "💥";
            ViewBag.Title = "Server Error";
            return View("ErrorPage");
        }
    }
}