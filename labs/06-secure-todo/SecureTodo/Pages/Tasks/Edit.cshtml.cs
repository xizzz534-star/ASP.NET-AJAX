using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SecureTodo.Data;
using SecureTodo.Models;

namespace SecureTodo.Pages.Tasks;

[Authorize]
public class EditModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly IAuthorizationService _auth;

    public EditModel(AppDbContext db, IAuthorizationService auth)
    {
        _db = db;
        _auth = auth;
    }

    [BindProperty]
    public TaskInput Input { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var task = await _db.TaskItems.FindAsync(id);
        if (task == null) return NotFound();

        // Resource-based авторизация: чужая задача -> 403 Forbidden
        var result = await _auth.AuthorizeAsync(User, task, "CanEditTask");
        if (!result.Succeeded) return Forbid();

        Input = new TaskInput
        {
            Title = task.Title,
            Description = task.Description,
            IsCompleted = task.IsCompleted
        };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var task = await _db.TaskItems.FindAsync(id);
        if (task == null) return NotFound();

        // Проверяем право и на POST — нельзя полагаться только на GET
        var result = await _auth.AuthorizeAsync(User, task, "CanEditTask");
        if (!result.Succeeded) return Forbid();

        if (!ModelState.IsValid)
            return Page();

        task.Title = Input.Title.Trim();
        task.Description = Input.Description;
        task.IsCompleted = Input.IsCompleted;
        await _db.SaveChangesAsync();

        return RedirectToPage("/Tasks/Index");
    }
}
