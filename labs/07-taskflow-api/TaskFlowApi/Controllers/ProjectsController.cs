using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlowApi.Data;
using TaskFlowApi.DTOs;
using TaskFlowApi.Exceptions;
using TaskFlowApi.Mapping;

namespace TaskFlowApi.Controllers;

/// <summary>Управление проектами.</summary>
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class ProjectsController(AppDbContext db) : ControllerBase
{
    /// <summary>Список всех проектов.</summary>
    /// <response code="200">Список проектов.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<ProjectDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProjectDto>>> GetAll() =>
        await db.Projects.AsNoTracking().OrderBy(p => p.Id).Select(MappingExtensions.ProjectProjection).ToListAsync();

    /// <summary>Получить проект по ID.</summary>
    /// <param name="id">Идентификатор проекта.</param>
    /// <response code="200">Проект найден.</response>
    /// <response code="404">Проект не найден.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProjectDto>> GetById(int id)
    {
        var dto = await db.Projects.AsNoTracking().Where(p => p.Id == id)
            .Select(MappingExtensions.ProjectProjection).FirstOrDefaultAsync();
        return dto ?? throw new NotFoundException($"Проект с id={id} не найден");
    }

    /// <summary>Создать проект.</summary>
    /// <param name="dto">Данные проекта.</param>
    /// <response code="201">Проект создан (заголовок Location указывает на ресурс).</response>
    /// <response code="400">Ошибка валидации.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProjectDto>> Create(CreateProjectDto dto)
    {
        var entity = dto.ToEntity();
        db.Projects.Add(entity);
        await db.SaveChangesAsync();
        var result = new ProjectDto
        {
            Id = entity.Id, Name = entity.Name, Description = entity.Description,
            CreatedAt = entity.CreatedAt, TaskCount = 0
        };
        return Created($"{Request.Path.Value!.TrimEnd('/')}/{result.Id}", result);
    }

    /// <summary>Полностью обновить проект.</summary>
    /// <param name="id">Идентификатор проекта.</param>
    /// <param name="dto">Новые данные.</param>
    /// <response code="204">Проект обновлён.</response>
    /// <response code="400">Ошибка валидации.</response>
    /// <response code="404">Проект не найден.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, UpdateProjectDto dto)
    {
        var entity = await db.Projects.FindAsync(id) ?? throw new NotFoundException($"Проект с id={id} не найден");
        entity.Name = dto.Name;
        entity.Description = dto.Description;
        await db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Удалить проект (вместе с задачами и комментариями).</summary>
    /// <param name="id">Идентификатор проекта.</param>
    /// <response code="204">Проект удалён.</response>
    /// <response code="404">Проект не найден.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Projects.FindAsync(id) ?? throw new NotFoundException($"Проект с id={id} не найден");
        db.Projects.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
