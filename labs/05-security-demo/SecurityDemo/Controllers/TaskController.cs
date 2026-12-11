using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using SecurityDemo.Data;
using SecurityDemo.Models;
using SecurityDemo.ViewModels;

namespace SecurityDemo.Controllers;

[Authorize]
public class TaskController : Controller
{
    private readonly AppDbContext _db;
    private readonly IAuthorizationService _auth;

    public TaskController(AppDbContext db, IAuthorizationService auth)
    {
        _db = db;
        _auth = auth;
    }

    public async Task<IActionResult> Index()
    {
        var tasks = await _db.Tasks
            .Include(t => t.User)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
        return View(tasks);
    }

    // Создавать могут только Admin и Author (запятая = ИЛИ)
    [Authorize(Roles = "Admin,Author")]
    [HttpGet]
    public IActionResult Create() => View(new TaskFormViewModel());

    [Authorize(Roles = "Admin,Author")]
    [HttpPost]
    public async Task<IActionResult> Create(TaskFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        _db.Tasks.Add(new TaskItem
        {
            Title = model.Title,
            Description = model.Description ?? "",
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // Resource-based authorization: проверяем конкретную задачу
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task == null) return NotFound();

        var result = await _auth.AuthorizeAsync(User, task, "CanEditTask");
        if (!result.Succeeded) return Forbid();   // 403 -> AccessDenied

        return View(new TaskFormViewModel { Id = task.Id, Title = task.Title, Description = task.Description });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, TaskFormViewModel model)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task == null) return NotFound();

        // Проверка нужна и в POST: иначе можно отправить форму чужой задачи напрямую
        var result = await _auth.AuthorizeAsync(User, task, "CanEditTask");
        if (!result.Succeeded) return Forbid();

        if (!ModelState.IsValid) return View(model);

        task.Title = model.Title;
        task.Description = model.Description ?? "";
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // AJAX-лайк: токен приходит в заголовке X-CSRF-TOKEN, проверяет AutoValidateAntiforgeryToken
    [HttpPost]
    public async Task<IActionResult> Like(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task == null) return NotFound();

        task.Likes++;
        await _db.SaveChangesAsync();
        return Json(new { likes = task.Likes });
    }
}
