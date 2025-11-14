using Microsoft.AspNetCore.Mvc;
using ABCretail.Services;
using ABCretail.Filters;

namespace ABCretail.Controllers
{
    [Route("Contracts")]
    [SessionAuth("Admin")]
    public class ContractMsController : Controller
    {
        private readonly ContractFileService _files;

        public ContractMsController(ContractFileService files)
        {
            _files = files;
        }

        // GET: Contracts/Upload
        [HttpGet("Upload")]
        public IActionResult Upload()
        {
            return View();
        }

        // POST: /Contracts/Upload
        [HttpPost("Upload")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            try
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
            }
            catch (Exception ex)
            {
                TempData["Err"] = $"Upload failed: {ex.Message}";
            }
            return RedirectToAction(nameof(Upload));
        }
    }
}