using Microsoft.AspNetCore.Mvc;
using CLDV6212_POE.Models;
using CLDV6212_POE.Services;

namespace CLDV6212_POE.Controllers;

public class ProductsController : Controller
{
    private readonly StorageService _storage;
    public ProductsController(StorageService storage) => _storage = storage;

    public IActionResult Index() => View(_storage.ListProducts());

    [HttpGet]
    public IActionResult Create() => View(new Product());

    [HttpPost]
    public async Task<IActionResult> Create(Product p)
    {
        if (!ModelState.IsValid) return View(p);
        await _storage.AddProductAsync(p);
        return RedirectToAction(nameof(Index));
    }
}
