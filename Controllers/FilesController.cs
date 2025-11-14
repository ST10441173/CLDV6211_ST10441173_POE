using Microsoft.AspNetCore.Mvc;
using CLDV6212_POE.Services;

namespace CLDV6212_POE.Controllers;

public class FilesController : Controller
{
    private readonly StorageService _storage;
    public FilesController(StorageService storage) => _storage = storage;

    public async Task<IActionResult> Index()
    {
        var files = await _storage.ListFilesAsync();
        return View(files);
    }

    [HttpPost]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file != null && file.Length > 0)
            await _storage.UploadFileAsync(file);
        return RedirectToAction(nameof(Index));
    }
}
