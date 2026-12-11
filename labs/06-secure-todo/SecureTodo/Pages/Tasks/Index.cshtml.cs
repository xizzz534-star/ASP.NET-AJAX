using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SecureTodo.Data;
using SecureTodo.Models;

namespace SecureTodo.Pages.Tasks;

[Authorize]
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly IAuthorizationService _auth;

    public IndexModel(AppDbContext db, IAuthorizationService auth)
    {
        _db = db;
        _auth = auth;
    }

    public List<TaskItem> Items { get; private set; } = new();

    public async Task OnGetAsync()
    {
        // Все видят все задачи, но кнопки показываются только тем, у кого есть право
        Items = await _db.TaskItems
            .Include(t => t.User)
            .OrderByDescending(t => t.Id)
            .ToListAsync();
    }

    // AJAX: «Отметить выполненной» (POST через fetch + заголовок X-CSRF-TOKEN)
    public async Task<IActionResult> OnPostCompleteAsync(int id)
    {
        var task = await _db.TaskItems.FindAsync(id);
        if (task == null) return NotFound();

        var result = await _auth.AuthorizeAsync(User, task, "CanEditTask");
        if (!result.Succeeded) return Forbid();

        task.IsCompleted = true;
        await _db.SaveChangesAsync();

        return new JsonResult(new { id = task.Id, isCompleted = true });
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var task = await _db.TaskItems.FindAsync(id);
        if (task == null) return NotFound();

        var result = await _auth.AuthorizeAsync(User, task, "CanEditTask");
        if (!result.Succeeded) return Forbid();

        _db.TaskItems.Remove(task);
        await _db.SaveChangesAsync();

        return RedirectToPage();
    }
}
