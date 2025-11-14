using Microsoft.AspNetCore.Mvc;
using CLDV6212_POE.Services;

namespace CLDV6212_POE.Controllers;

public class QueueController : Controller
{
    private readonly StorageService _storage;
    public QueueController(StorageService storage) => _storage = storage;

    public async Task<IActionResult> Index()
    {
        var msgs = await _storage.PeekAsync();
        return View(msgs);
    }

    [HttpPost]
    public async Task<IActionResult> Enqueue(string message)
    {
        if (!string.IsNullOrWhiteSpace(message))
            await _storage.EnqueueAsync(message);
        return RedirectToAction(nameof(Index));
    }
}
