using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureTodo.Data;
using SecureTodo.Models;
using SecureTodo.Security;

namespace SecureTodo.Controllers;

// JWT — схема аутентификации для всего API. Без токена -> 401.
[ApiController]
[Route("api/tasks")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class TasksApiController : ControllerBase
{
    private const string Bearer = JwtBearerDefaults.AuthenticationScheme;

    private readonly AppDbContext _db;
    private readonly IAuthorizationService _auth;

    public TasksApiController(AppDbContext db, IAuthorizationService auth)
    {
        _db = db;
        _auth = auth;
    }

    private static TaskDto ToDto(TaskItem t) => new()
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        CreatedAt = t.CreatedAt,
        IsCompleted = t.IsCompleted,
        UserId = t.UserId
    };

    /// <summary>Обычный пользователь видит только свои задачи, админ — все.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetAll()
    {
        var query = _db.TaskItems.AsNoTracking();

        if (!User.IsInRole("Admin"))
        {
            var userId = User.GetUserId();
            query = query.Where(t => t.UserId == userId);
        }

        var items = await query.OrderByDescending(t => t.Id).ToListAsync();
        return Ok(items.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskDto>> GetById(int id)
    {
        var task = await _db.TaskItems.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
        if (task == null) return NotFound();

        if (!User.IsInRole("Admin") && task.UserId != User.GetUserId())
            return Forbid(Bearer);

        return Ok(ToDto(task));
    }

    /// <summary>UserId берётся из claims токена, а не из тела запроса.</summary>
    [HttpPost]
    public async Task<ActionResult<TaskDto>> Create([FromBody] TaskCreateDto dto)
    {
        var userId = User.GetUserId();
        if (userId == null) return Unauthorized();

        var task = new TaskItem
        {
            Title = dto.Title.Trim(),
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow,
            UserId = userId
        };

        _db.TaskItems.Add(task);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = task.Id }, ToDto(task));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] TaskUpdateDto dto)
    {
        var task = await _db.TaskItems.FindAsync(id);
        if (task == null) return NotFound();

        var authResult = await _auth.AuthorizeAsync(User, task, "CanEditTask");
        if (!authResult.Succeeded) return Forbid(Bearer);

        task.Title = dto.Title.Trim();
        task.Description = dto.Description;
        task.IsCompleted = dto.IsCompleted;
        await _db.SaveChangesAsync();

        return Ok(ToDto(task));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _db.TaskItems.FindAsync(id);
        if (task == null) return NotFound();

        var authResult = await _auth.AuthorizeAsync(User, task, "CanEditTask");
        if (!authResult.Succeeded) return Forbid(Bearer);

        _db.TaskItems.Remove(task);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
