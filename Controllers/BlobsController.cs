using Microsoft.AspNetCore.Mvc;
using CLDV6212_POE.Services;

namespace CLDV6212_POE.Controllers;

public class BlobsController : Controller
{
    private readonly StorageService _storage;
    public BlobsController(StorageService storage) => _storage = storage;

    public async Task<IActionResult> Index()
    {
        var urls = await _storage.ListBlobsAsync();
        return View(urls);
    }

    [HttpPost]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0) return RedirectToAction(nameof(Index));
        await _storage.UploadBlobAsync(file);
        return RedirectToAction(nameof(Index));
    }
}
