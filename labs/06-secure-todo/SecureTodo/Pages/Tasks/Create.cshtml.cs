using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SecureTodo.Data;
using SecureTodo.Models;

namespace SecureTodo.Pages.Tasks;

// Только вошедшие пользователи; анонимный -> редирект на /Login
[Authorize]
public class CreateModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly UserManager<AppUser> _userManager;

    public CreateModel(AppDbContext db, UserManager<AppUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    [BindProperty]
    public TaskInput Input { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var userId = _userManager.GetUserId(User);
        if (userId == null)
            return Challenge();

        _db.TaskItems.Add(new TaskItem
        {
            Title = Input.Title.Trim(),
            Description = Input.Description,
            CreatedAt = DateTime.UtcNow,
            UserId = userId          // владелец — текущий пользователь
        });
        await _db.SaveChangesAsync();

        return RedirectToPage("/Tasks/Index");
    }
}
