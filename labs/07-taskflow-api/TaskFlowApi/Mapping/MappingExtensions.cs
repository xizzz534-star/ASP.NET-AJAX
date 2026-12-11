using System.Linq.Expressions;
using TaskFlowApi.DTOs;
using TaskFlowApi.Entities;

namespace TaskFlowApi.Mapping;

public static class MappingExtensions
{
    // Проекции (Expression) транслируются в SQL, поэтому TaskCount считается в БД.
    public static readonly Expression<Func<Project, ProjectDto>> ProjectProjection = p => new ProjectDto
    {
        Id = p.Id, Name = p.Name, Description = p.Description, CreatedAt = p.CreatedAt, TaskCount = p.Tasks.Count
    };

    public static readonly Expression<Func<TaskItem, TaskItemDto>> TaskV1Projection = t => new TaskItemDto
    {
        Id = t.Id, Title = t.Title, Description = t.Description, Status = t.Status, ProjectId = t.ProjectId,
        AssignedToId = t.AssignedToId,
        AssignedToUsername = t.AssignedTo != null ? t.AssignedTo.Username : null,
        DueDate = t.DueDate
    };

    public static readonly Expression<Func<TaskItem, TaskItemV2Dto>> TaskV2Projection = t => new TaskItemV2Dto
    {
        Id = t.Id, Title = t.Title, Status = t.Status, Priority = t.Priority, ProjectId = t.ProjectId,
        AssignedToId = t.AssignedToId,
        AssignedToUsername = t.AssignedTo != null ? t.AssignedTo.Username : null,
        DueDate = t.DueDate, CreatedAt = t.CreatedAt
    };

    public static readonly Expression<Func<Comment, CommentDto>> CommentProjection = c => new CommentDto
    {
        Id = c.Id, TaskItemId = c.TaskItemId, AuthorUsername = c.Author!.Username,
        Content = c.Content, CreatedAt = c.CreatedAt
    };

    public static Project ToEntity(this CreateProjectDto d) =>
        new() { Name = d.Name, Description = d.Description, CreatedAt = DateTime.UtcNow };

    public static TaskItem ToEntity(this CreateTaskDto d) => new()
    {
        Title = d.Title, Description = d.Description, Status = d.Status ?? TaskItemStatus.ToDo,
        ProjectId = d.ProjectId, AssignedToId = d.AssignedToId, DueDate = d.DueDate?.ToUniversalTime(),
        CreatedAt = DateTime.UtcNow
    };

    public static TaskItem ToEntity(this CreateTaskV2Dto d) => new()
    {
        Title = d.Title, Description = d.Description, Status = d.Status ?? TaskItemStatus.ToDo,
        Priority = d.Priority ?? TaskPriority.Medium,
        ProjectId = d.ProjectId, AssignedToId = d.AssignedToId, DueDate = d.DueDate?.ToUniversalTime(),
        CreatedAt = DateTime.UtcNow
    };
}
