using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureVault.Services;

namespace SecureVault.Controllers
{
    // Sirf Manager ya Admin access kar sakta hai
    [Authorize(Policy = "SeniorManager")]
    public class ManagerController : Controller
    {
        // Saare pending documents dikhao
        public IActionResult Index()
        {
            var docs = DocumentStore.GetAll()
                .OrderByDescending(d => d.UploadedAt)
                .ToList();

            return View(docs);
        }

        // Document approve karo
        [HttpPost]
        public IActionResult Approve(int id)
        {
            var doc = DocumentStore.GetById(id);
            if (doc != null)
            {
                doc.Status = "Approved";
                TempData["Success"] = $"'{doc.Title}' approve ho gaya!";
            }
            return RedirectToAction("Index");
        }

        // Document reject karo
        [HttpPost]
        public IActionResult Reject(int id)
        {
            var doc = DocumentStore.GetById(id);
            if (doc != null)
            {
                doc.Status = "Rejected";
                TempData["Success"] = $"'{doc.Title}' reject ho gaya!";
            }
            return RedirectToAction("Index");
        }
    }
}