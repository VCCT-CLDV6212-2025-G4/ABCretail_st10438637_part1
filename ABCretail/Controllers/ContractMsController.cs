using Microsoft.AspNetCore.Mvc;
using ABCretail.Services;

namespace ABCretail.Controllers
{
    public class ContractMsController : Controller
    {
        private readonly ContractFileService _files;

        public ContractMsController(ContractFileService files)
        {
            _files = files;
        }

        // GET: Contracts/Upload
        public IActionResult Upload()
        {
            return View();
        }

        // POST: Contracts/Upload
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (ext == ".pdf" || ext == ".docx" || ext == ".txt")
                {
                    await _files.UploadAsync(file);

                    TempData["Ok"] = "File uploaded successfully!";
                }
                else
                {
                    TempData["Err"] = "Only .pdf, .docx and .txt files are allowed.";
                }
            }
            else
            {
                TempData["Err"] = "Please select a file.";
            }
            return RedirectToAction(nameof(Upload));
        }
    }
}