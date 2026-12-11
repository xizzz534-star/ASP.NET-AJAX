using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlowApi.Data;
using TaskFlowApi.DTOs;
using TaskFlowApi.Entities;
using TaskFlowApi.Exceptions;
using TaskFlowApi.Mapping;

namespace TaskFlowApi.Controllers;

/// <summary>Управление задачами (API v2): Priority, пагинация, идемпотентное создание.</summary>
[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/tasks")]
[Produces("application/json")]
public class TasksV2Controller(AppDbContext db) : ControllerBase
{
    /// <summary>Список задач с пагинацией, фильтрацией и сортировкой.</summary>
    /// <param name="page">Номер страницы (по умолчанию 1).</param>
    /// <param name="pageSize">Размер страницы (по умолчанию 10, максимум 50).</param>
    /// <param name="status">Фильтр по статусу (ToDo, InProgress, Done).</param>
    /// <param name="priority">Фильтр по приоритету (Low, Medium, High).</param>
    /// <param name="sortBy">Поле сортировки: title, dueDate, createdAt (по умолчанию createdAt).</param>
    /// <param name="sortDir">Направление: asc или desc (по умолчанию asc).</param>
    /// <param name="search">Поиск по Title (содержит).</param>
    /// <response code="200">Страница задач.</response>
    /// <response code="400">Некорректные параметры (например, pageSize &gt; 50).</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<TaskItemV2Dto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<TaskItemV2Dto>>> GetPaged(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] TaskItemStatus? status = null,
        [FromQuery] TaskPriority? priority = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortDir = null,
        [FromQuery] string? search = null)
    {
        if (page < 1)
            return Problem("page должен быть >= 1", statusCode: 400, title: "Bad Request");
        if (pageSize < 1 || pageSize > 50)
            return Problem("pageSize должен быть в диапазоне 1–50", statusCode: 400, title: "Bad Request");

        bool desc;
        switch (sortDir?.ToLowerInvariant())
        {
            case null or "" or "asc": desc = false; break;
            case "desc": desc = true; break;
            default: return Problem("sortDir должен быть asc или desc", statusCode: 400, title: "Bad Request");
        }

        IQueryable<TaskItem> q = db.Tasks.AsNoTracking();
        if (status.HasValue) q = q.Where(t => t.Status == status.Value);
        if (priority.HasValue) q = q.Where(t => t.Priority == priority.Value);
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(t => t.Title.Contains(search));

        IOrderedQueryable<TaskItem>? ordered = sortBy?.ToLowerInvariant() switch
        {
            null or "" or "createdat" => desc ? q.OrderByDescending(t => t.CreatedAt) : q.OrderBy(t => t.CreatedAt),
            "title" => desc ? q.OrderByDescending(t => t.Title) : q.OrderBy(t => t.Title),
            "duedate" => desc ? q.OrderByDescending(t => t.DueDate) : q.OrderBy(t => t.DueDate),
            _ => null
        };
        if (ordered is null)
            return Problem("sortBy должен быть: title, dueDate или createdAt", statusCode: 400, title: "Bad Request");

        var total = await q.CountAsync();
        var items = await ordered.ThenBy(t => t.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(MappingExtensions.TaskV2Projection).ToListAsync();

        return new PagedResult<TaskItemV2Dto> { Items = items, Page = page, PageSize = pageSize, TotalCount = total };
    }

    /// <summary>Получить задачу по ID.</summary>
    /// <param name="id">Идентификатор задачи.</param>
    /// <response code="200">Задача найдена.</response>
    /// <response code="404">Задача не найдена.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TaskItemV2Dto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskItemV2Dto>> GetById(int id)
    {
        var dto = await db.Tasks.AsNoTracking().Where(t => t.Id == id)
            .Select(MappingExtensions.TaskV2Projection).FirstOrDefaultAsync();
        return dto ?? throw new NotFoundException($"Задача с id={id} не найдена");
    }

    /// <summary>Создать задачу. Требуется заголовок X-Idempotency-Key (GUID).</summary>
    /// <param name="dto">Данные задачи.</param>
    /// <response code="201">Задача создана (или повторно возвращён сохранённый ответ).</response>
    /// <response code="400">Нет X-Idempotency-Key или ошибка валидации.</response>
    /// <response code="404">Проект или исполнитель не найден.</response>
    /// <response code="409">Ключ уже использован с другим телом запроса.</response>
    [HttpPost]
    [ProducesResponseType(typeof(TaskItemV2Dto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TaskItemV2Dto>> Create(
        [FromHeader(Name = "X-Idempotency-Key")] Guid? idempotencyKey, CreateTaskV2Dto dto)
    {
        await db.EnsureProjectAndAssigneeAsync(dto.ProjectId, dto.AssignedToId);
        var entity = dto.ToEntity();
        db.Tasks.Add(entity);
        await db.SaveChangesAsync();
        var result = await db.Tasks.AsNoTracking().Where(t => t.Id == entity.Id)
            .Select(MappingExtensions.TaskV2Projection).FirstAsync();
        return Created($"{Request.Path.Value!.TrimEnd('/')}/{result.Id}", result);
    }

    /// <summary>Полностью обновить задачу.</summary>
    /// <param name="id">Идентификатор задачи.</param>
    /// <param name="dto">Новые данные.</param>
    /// <response code="204">Задача обновлена.</response>
    /// <response code="400">Ошибка валидации.</response>
    /// <response code="404">Задача или исполнитель не найдены.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, UpdateTaskV2Dto dto)
    {
        var entity = await db.Tasks.FindAsync(id) ?? throw new NotFoundException($"Задача с id={id} не найдена");
        await db.EnsureProjectAndAssigneeAsync(entity.ProjectId, dto.AssignedToId);
        entity.Title = dto.Title;
        entity.Description = dto.Description;
        entity.Status = dto.Status!.Value;
        if (dto.Priority.HasValue) entity.Priority = dto.Priority.Value;
        entity.AssignedToId = dto.AssignedToId;
        entity.DueDate = dto.DueDate?.ToUniversalTime();
        await db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Сменить статус задачи. Нельзя завершить (Done) задачу без комментариев.</summary>
    /// <param name="id">Идентификатор задачи.</param>
    /// <param name="dto">Новый статус.</param>
    /// <response code="200">Статус изменён.</response>
    /// <response code="404">Задача не найдена.</response>
    /// <response code="422">Нарушено бизнес-правило.</response>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(TaskItemV2Dto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TaskItemV2Dto>> UpdateStatus(int id, UpdateTaskStatusDto dto)
    {
        var entity = await db.Tasks.FindAsync(id) ?? throw new NotFoundException($"Задача с id={id} не найдена");
        if (dto.Status == TaskItemStatus.Done && !await db.Comments.AnyAsync(c => c.TaskItemId == id))
            throw new BusinessRuleException("Нельзя завершить задачу без комментариев");
        entity.Status = dto.Status!.Value;
        await db.SaveChangesAsync();
        return await db.Tasks.AsNoTracking().Where(t => t.Id == id).Select(MappingExtensions.TaskV2Projection).FirstAsync();
    }

    /// <summary>Удалить задачу (вместе с комментариями).</summary>
    /// <param name="id">Идентификатор задачи.</param>
    /// <response code="204">Задача удалена.</response>
    /// <response code="404">Задача не найдена.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Tasks.FindAsync(id) ?? throw new NotFoundException($"Задача с id={id} не найдена");
        db.Tasks.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
