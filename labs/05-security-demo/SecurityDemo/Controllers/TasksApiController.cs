using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecurityDemo.Data;

namespace SecurityDemo.Controllers;

// Здесь работает ТОЛЬКО схема JWT (cookie игнорируется)
[ApiController]
[Route("api/tasks")]
[IgnoreAntiforgeryToken]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class TasksApiController : ControllerBase
{
    private readonly AppDbContext _db;

    public TasksApiController(AppDbContext db)
    {
        _db = db;
    }

    // Админ видит все задачи, остальные - только свои
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var query = _db.Tasks.AsQueryable();

        if (!User.IsInRole("Admin"))
            query = query.Where(t => t.UserId == userId);

        var items = await query
            .Select(t => new { t.Id, t.Title, t.Description, t.Likes })
            .ToListAsync();

        return Ok(items);
    }
}
