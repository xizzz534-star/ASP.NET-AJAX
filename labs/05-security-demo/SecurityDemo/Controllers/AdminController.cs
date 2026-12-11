using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecurityDemo.Data;
using SecurityDemo.Models;
using SecurityDemo.ViewModels;

namespace SecurityDemo.Controllers;

[Authorize(Policy = "RequireAdmin")]
public class AdminController : Controller
{
    private readonly UserManager<AppUser> _userManager;

    public AdminController(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();
        var rows = new List<UserRowViewModel>();

        foreach (var u in users)
        {
            rows.Add(new UserRowViewModel
            {
                Id = u.Id,
                Email = u.Email ?? "",
                FullName = u.FullName,
                Roles = await _userManager.GetRolesAsync(u)
            });
        }

        return View(rows);
    }

    [HttpPost]
    public async Task<IActionResult> SetRole(string id, string role)
    {
        // Белый список: нельзя назначить произвольную строку как роль
        if (!DbSeeder.Roles.Contains(role)) return BadRequest();

        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var current = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, current);
        await _userManager.AddToRoleAsync(user, role);

        return RedirectToAction(nameof(Index));
    }
}
