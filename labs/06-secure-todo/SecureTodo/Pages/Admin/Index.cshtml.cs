using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SecureTodo.Models;

namespace SecureTodo.Pages.Admin;

// Обычный пользователь -> 403, неавторизованный -> редирект на /Login
[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    public static readonly string[] AllRoles = { "Admin", "Author", "User" };

    private readonly UserManager<AppUser> _userManager;

    public IndexModel(UserManager<AppUser> userManager) => _userManager = userManager;

    public record UserRow(string Id, string Email, string FullName, IList<string> Roles);

    public List<UserRow> Users { get; } = new();

    [TempData]
    public string? Message { get; set; }

    [TempData]
    public string? Error { get; set; }

    public async Task OnGetAsync() => await LoadUsersAsync();

    public async Task<IActionResult> OnPostChangeRoleAsync(string userId, string newRole)
    {
        if (!AllRoles.Contains(newRole))
        {
            Error = "Недопустимая роль.";
            return RedirectToPage();
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return NotFound();

        // Нельзя снять роль Admin с самого себя
        if (user.Id == _userManager.GetUserId(User) && newRole != "Admin")
        {
            Error = "Нельзя снять роль Admin с самого себя.";
            return RedirectToPage();
        }

        var oldRoles = await _userManager.GetRolesAsync(user);
        var removeResult = await _userManager.RemoveFromRolesAsync(user, oldRoles);
        if (!removeResult.Succeeded)
        {
            Error = "Не удалось снять старые роли.";
            return RedirectToPage();
        }

        var addResult = await _userManager.AddToRoleAsync(user, newRole);
        if (!addResult.Succeeded)
        {
            Error = "Не удалось назначить новую роль.";
            return RedirectToPage();
        }

        // Cookie пользователя обновится при его следующем запросе (SecurityStampValidator),
        // security stamp намеренно НЕ меняем — иначе пользователя разлогинит.
        Message = $"Роль пользователя {user.Email} изменена на {newRole}.";
        return RedirectToPage();
    }

    private async Task LoadUsersAsync()
    {
        var users = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();
        foreach (var u in users)
        {
            Users.Add(new UserRow(u.Id, u.Email ?? string.Empty, u.FullName, await _userManager.GetRolesAsync(u)));
        }
    }
}
