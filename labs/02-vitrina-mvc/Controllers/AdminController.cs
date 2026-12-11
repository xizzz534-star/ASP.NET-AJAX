using Microsoft.AspNetCore.Mvc;
using Vitrina.Models;
using Vitrina.Services;

namespace Vitrina.Controllers;

// Учебная админ-панель (без авторизации): управление товарами
public class AdminController : Controller
{
    private readonly IWebHostEnvironment _env;

    public AdminController(IWebHostEnvironment env) => _env = env;

    private void FillLists()
    {
        var imgDir = Path.Combine(_env.WebRootPath, "img");
        ViewBag.Images = Directory.Exists(imgDir)
            ? Directory.GetFiles(imgDir).Select(Path.GetFileName).OrderBy(n => n).ToList()
            : new List<string?> { "placeholder.svg" };
        ViewBag.Tags = ProductRepository.All.Select(p => p.Tag).Distinct().ToList();
    }

    public IActionResult Index() => View(ProductRepository.All.OrderBy(p => p.Id).ToList());

    public IActionResult Create()
    {
        FillLists();
        return View("Edit", new Product { Stock = 1 });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(Product product)
    {
        Validate(product);
        if (!ModelState.IsValid)
        {
            FillLists();
            return View("Edit", product);
        }
        ProductRepository.Add(product);
        TempData["Success"] = $"Товар «{product.Name}» добавлен";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var product = ProductRepository.Get(id);
        if (product == null) return NotFound();
        FillLists();
        return View(product);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(Product product)
    {
        Validate(product);
        if (!ModelState.IsValid)
        {
            FillLists();
            return View(product);
        }
        if (!ProductRepository.Update(product)) return NotFound();
        TempData["Success"] = $"Товар «{product.Name}» сохранён";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var name = ProductRepository.Get(id)?.Name;
        if (ProductRepository.Delete(id))
            TempData["Success"] = $"Товар «{name}» удалён";
        else
            TempData["Error"] = "Товар не найден";
        return RedirectToAction(nameof(Index));
    }

    private void Validate(Product p)
    {
        if (p.OldPrice.HasValue && p.OldPrice.Value <= p.Price)
            ModelState.AddModelError(nameof(Product.OldPrice), "Старая цена должна быть больше текущей");
    }
}
