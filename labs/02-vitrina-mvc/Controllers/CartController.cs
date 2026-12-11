using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Vitrina.Models;
using Vitrina.Services;

namespace Vitrina.Controllers;

public class CartController : Controller
{
    private const string CartKey = "cart";
    private const string CountKey = "cartCount";

    private Dictionary<int, int> Load()
    {
        var json = HttpContext.Session.GetString(CartKey);
        return string.IsNullOrEmpty(json)
            ? new Dictionary<int, int>()
            : JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? new Dictionary<int, int>();
    }

    private void Save(Dictionary<int, int> cart)
    {
        HttpContext.Session.SetString(CartKey, JsonSerializer.Serialize(cart));
        HttpContext.Session.SetInt32(CountKey, cart.Values.Sum());
    }

    public IActionResult Index()
    {
        var cart = Load();
        var vm = new CartViewModel();
        foreach (var (id, qty) in cart)
        {
            var p = ProductRepository.All.FirstOrDefault(x => x.Id == id);
            if (p == null) continue;
            vm.Items.Add(new CartLine { Id = p.Id, Name = p.Name, Image = p.Image, Price = p.Price, Quantity = qty });
        }
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Add(int id, string? tag)
    {
        var product = ProductRepository.All.FirstOrDefault(p => p.Id == id);
        if (product == null || product.Stock == 0)
        {
            TempData["Error"] = "Товара нет в наличии";
            return RedirectToAction("Index", "Catalog", new { tag });
        }

        var cart = Load();
        cart.TryGetValue(id, out var current);
        cart[id] = Math.Min(current + 1, product.Stock);
        Save(cart);

        TempData["Success"] = "Товар добавлен в корзину";
        return RedirectToAction("Index", "Catalog", new { tag });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Remove(int id)
    {
        var cart = Load();
        cart.Remove(id);
        Save(cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Confirm()
    {
        var cart = Load();
        if (cart.Count == 0)
        {
            TempData["Warning"] = "Корзина пуста";
            return RedirectToAction(nameof(Index));
        }

        Save(new Dictionary<int, int>());
        TempData["Success"] = "Заказ оформлен. Спасибо за заказ!";
        return RedirectToAction(nameof(Thanks));
    }

    public IActionResult Thanks() => View();
}
