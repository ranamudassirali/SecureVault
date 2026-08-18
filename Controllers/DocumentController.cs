using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SecureVault.Models;
using SecureVault.Services;

namespace SecureVault.Controllers
{
    // Poora controller protect — sirf logged-in users
    [Authorize]
    public class DocumentController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        public DocumentController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        // Employee apne documents dekhe
        public IActionResult Index()
        {
            // User.Identity.Name se current user ka email milta hai
            var userId = _userManager.GetUserId(User);

            // Sirf is user ke documents
            var myDocs = DocumentStore.GetAll()
                .Where(d => d.UploadedByUserId == userId)
                .ToList();

            return View(myDocs);
        }

        // Sirf IT department wale confidential docs dekh sakte hain
        // Policy check karta hai department — role nahi
        [Authorize(Policy = "ITDepartmentOnly")]
        public IActionResult Confidential()
        {
            var docs = DocumentStore.GetAll()
                .Where(d => d.Category == "Confidential")
                .ToList();

            return View(docs);
        }

        // Sirf established employees (1+ din purane accounts)
        [Authorize(Policy = "EstablishedEmployee")]
        public IActionResult Sensitive()
        {
            var docs = DocumentStore.GetAll()
                .Where(d => d.Category == "Internal")
                .ToList();

            return View(docs);
        }

        // Document upload form
        [HttpGet]
        public IActionResult Upload() => View();

        [HttpPost]
        public IActionResult Upload(Document model)
        {
            if (!ModelState.IsValid) return View(model);

            var userId = _userManager.GetUserId(User);
            var userName = _userManager.GetUserName(User);

            var doc = new Document
            {
                Id = DocumentStore.NextId(),
                Title = model.Title,
                Content = model.Content,
                Category = model.Category,
                UploadedByUserId = userId!,
                UploadedByName = userName!,
                UploadedAt = DateTime.UtcNow,
                Status = "Pending"
            };

            DocumentStore.Add(doc);

            TempData["Success"] = "Document upload ho gaya! Manager review karega.";
            return RedirectToAction("Index");
        }
    }
}