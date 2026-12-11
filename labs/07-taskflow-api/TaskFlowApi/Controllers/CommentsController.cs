using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlowApi.Data;
using TaskFlowApi.DTOs;
using TaskFlowApi.Entities;
using TaskFlowApi.Exceptions;
using TaskFlowApi.Mapping;

namespace TaskFlowApi.Controllers;

/// <summary>Комментарии к задачам (вложенный ресурс).</summary>
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api")]
[Route("api/v{version:apiVersion}")]
[Produces("application/json")]
public class CommentsController(AppDbContext db) : ControllerBase
{
    /// <summary>Список комментариев задачи.</summary>
    /// <param name="taskId">Идентификатор задачи.</param>
    /// <response code="200">Список комментариев.</response>
    /// <response code="404">Задача не найдена.</response>
    [HttpGet("tasks/{taskId:int}/comments")]
    [ProducesResponseType(typeof(List<CommentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<CommentDto>>> GetByTask(int taskId)
    {
        if (!await db.Tasks.AnyAsync(t => t.Id == taskId))
            throw new NotFoundException($"Задача с id={taskId} не найдена");
        return await db.Comments.AsNoTracking().Where(c => c.TaskItemId == taskId)
            .OrderBy(c => c.CreatedAt).ThenBy(c => c.Id).Select(MappingExtensions.CommentProjection).ToListAsync();
    }

    /// <summary>Добавить комментарий к задаче.</summary>
    /// <param name="taskId">Идентификатор задачи.</param>
    /// <param name="dto">Текст комментария и автор.</param>
    /// <response code="201">Комментарий создан.</response>
    /// <response code="400">Ошибка валидации.</response>
    /// <response code="404">Задача или автор не найдены.</response>
    [HttpPost("tasks/{taskId:int}/comments")]
    [ProducesResponseType(typeof(CommentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CommentDto>> Create(int taskId, CreateCommentDto dto)
    {
        if (!await db.Tasks.AnyAsync(t => t.Id == taskId))
            throw new NotFoundException($"Задача с id={taskId} не найдена");
        if (!await db.Users.AnyAsync(u => u.Id == dto.AuthorId))
            throw new NotFoundException($"Пользователь с id={dto.AuthorId} не найден");

        var entity = new Comment { TaskItemId = taskId, AuthorId = dto.AuthorId, Content = dto.Content, CreatedAt = DateTime.UtcNow };
        db.Comments.Add(entity);
        await db.SaveChangesAsync();
        var result = await db.Comments.AsNoTracking().Where(c => c.Id == entity.Id)
            .Select(MappingExtensions.CommentProjection).FirstAsync();
        return Created(Request.Path.Value!, result);
    }

    /// <summary>Удалить комментарий.</summary>
    /// <param name="id">Идентификатор комментария.</param>
    /// <response code="204">Комментарий удалён.</response>
    /// <response code="404">Комментарий не найден.</response>
    [HttpDelete("comments/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Comments.FindAsync(id) ?? throw new NotFoundException($"Комментарий с id={id} не найден");
        db.Comments.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
