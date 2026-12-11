using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlowApi.Data;
using TaskFlowApi.DTOs;
using TaskFlowApi.Exceptions;
using TaskFlowApi.Mapping;

namespace TaskFlowApi.Controllers;

/// <summary>Управление задачами (API v1, устарела).</summary>
[ApiController]
[ApiVersion("1.0", Deprecated = true)]
[Route("api/tasks")]
[Route("api/v{version:apiVersion}/tasks")]
[Produces("application/json")]
public class TasksController(AppDbContext db) : ControllerBase
{
    /// <summary>Список всех задач.</summary>
    /// <response code="200">Список задач.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<TaskItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TaskItemDto>>> GetAll() =>
        await db.Tasks.AsNoTracking().OrderBy(t => t.Id).Select(MappingExtensions.TaskV1Projection).ToListAsync();

    /// <summary>Получить задачу по ID.</summary>
    /// <param name="id">Идентификатор задачи.</param>
    /// <response code="200">Задача найдена.</response>
    /// <response code="404">Задача не найдена.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TaskItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskItemDto>> GetById(int id)
    {
        var dto = await db.Tasks.AsNoTracking().Where(t => t.Id == id)
            .Select(MappingExtensions.TaskV1Projection).FirstOrDefaultAsync();
        return dto ?? throw new NotFoundException($"Задача с id={id} не найдена");
    }

    /// <summary>Создать задачу. Если Status не указан — ToDo.</summary>
    /// <param name="dto">Данные задачи.</param>
    /// <response code="201">Задача создана.</response>
    /// <response code="400">Ошибка валидации.</response>
    /// <response code="404">Проект или исполнитель не найден.</response>
    [HttpPost]
    [ProducesResponseType(typeof(TaskItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskItemDto>> Create(CreateTaskDto dto)
    {
        await db.EnsureProjectAndAssigneeAsync(dto.ProjectId, dto.AssignedToId);
        var entity = dto.ToEntity();
        db.Tasks.Add(entity);
        await db.SaveChangesAsync();
        var result = await db.Tasks.AsNoTracking().Where(t => t.Id == entity.Id)
            .Select(MappingExtensions.TaskV1Projection).FirstAsync();
        return Created($"{Request.Path.Value!.TrimEnd('/')}/{result.Id}", result);
    }

    /// <summary>Полностью обновить задачу. Status обязателен.</summary>
    /// <param name="id">Идентификатор задачи.</param>
    /// <param name="dto">Новые данные.</param>
    /// <response code="204">Задача обновлена.</response>
    /// <response code="400">Ошибка валидации (в т.ч. не указан Status).</response>
    /// <response code="404">Задача, проект или исполнитель не найдены.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, UpdateTaskDto dto)
    {
        var entity = await db.Tasks.FindAsync(id) ?? throw new NotFoundException($"Задача с id={id} не найдена");
        await db.EnsureProjectAndAssigneeAsync(entity.ProjectId, dto.AssignedToId);
        entity.Title = dto.Title;
        entity.Description = dto.Description;
        entity.Status = dto.Status!.Value;
        entity.AssignedToId = dto.AssignedToId;
        entity.DueDate = dto.DueDate?.ToUniversalTime();
        await db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Удалить задачу (вместе с комментариями).</summary>
    /// <param name="id">Идентификатор задачи.</param>
    /// <response code="204">Задача удалена.</response>
    /// <response code="404">Задача не найдена.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Tasks.FindAsync(id) ?? throw new NotFoundException($"Задача с id={id} не найдена");
        db.Tasks.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
