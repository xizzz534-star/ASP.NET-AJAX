using Microsoft.AspNetCore.Mvc;
using Vitrina.Models;
using Vitrina.Services;

namespace Vitrina.Controllers;

public class CatalogController : Controller
{
    // Фильтрация по тегу выполняется на сервере: /Catalog?tag=Книги
    public IActionResult Index(string? tag)
    {
        var products = ProductRepository.All.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(tag))
            products = products.Where(p => p.Tag == tag);

        var vm = new CatalogViewModel
        {
            Products = products.ToList(),
            Tags = ProductRepository.All.Select(p => p.Tag).Distinct().ToList(),
            CurrentTag = string.IsNullOrWhiteSpace(tag) ? null : tag
        };
        return View(vm);
    }
}
