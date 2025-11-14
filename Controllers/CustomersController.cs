using Microsoft.AspNetCore.Mvc;
using CLDV6212_POE.Models;
using CLDV6212_POE.Services;

namespace CLDV6212_POE.Controllers;

public class CustomersController : Controller
{
    private readonly StorageService _storage;
    public CustomersController(StorageService storage) => _storage = storage;

    public IActionResult Index() => View(_storage.ListCustomers());

    [HttpGet]
    public IActionResult Create() => View(new Customer());

    [HttpPost]
    public async Task<IActionResult> Create(Customer c)
    {
        if (!ModelState.IsValid) return View(c);
        await _storage.AddCustomerAsync(c);
        return RedirectToAction(nameof(Index));
    }
}
