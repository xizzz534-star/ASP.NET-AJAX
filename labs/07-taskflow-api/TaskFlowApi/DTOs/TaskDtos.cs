using System.ComponentModel.DataAnnotations;
using TaskFlowApi.Entities;
using TaskFlowApi.Validation;

namespace TaskFlowApi.DTOs;

// ===================== v1 =====================

/// <summary>Задача (ответ API v1).</summary>
public class TaskItemDto
{
    /// <summary>Идентификатор задачи.</summary>
    public int Id { get; set; }
    /// <summary>Заголовок.</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary>Описание.</summary>
    public string? Description { get; set; }
    /// <summary>Статус: ToDo, InProgress, Done.</summary>
    public TaskItemStatus Status { get; set; }
    /// <summary>Идентификатор проекта.</summary>
    public int ProjectId { get; set; }
    /// <summary>Идентификатор исполнителя.</summary>
    public int? AssignedToId { get; set; }
    /// <summary>Имя исполнителя (Email и PasswordHash не отдаются).</summary>
    public string? AssignedToUsername { get; set; }
    /// <summary>Срок выполнения.</summary>
    public DateTime? DueDate { get; set; }
}

/// <summary>Данные для создания задачи (v1).</summary>
public class CreateTaskDto
{
    /// <summary>Заголовок (минимум 5 символов).</summary>
    [Required, StringLength(200, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;
    /// <summary>Описание.</summary>
    [StringLength(2000)]
    public string? Description { get; set; }
    /// <summary>Статус. Если не указан — ToDo.</summary>
    public TaskItemStatus? Status { get; set; }
    /// <summary>Идентификатор проекта.</summary>
    [Range(1, int.MaxValue)]
    public int ProjectId { get; set; }
    /// <summary>Идентификатор исполнителя.</summary>
    public int? AssignedToId { get; set; }
    /// <summary>Срок выполнения (должен быть в будущем).</summary>
    [FutureDate]
    public DateTime? DueDate { get; set; }
}

/// <summary>Данные для полного обновления задачи (v1).</summary>
public class UpdateTaskDto
{
    /// <summary>Заголовок (минимум 5 символов).</summary>
    [Required, StringLength(200, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;
    /// <summary>Описание.</summary>
    [StringLength(2000)]
    public string? Description { get; set; }
    /// <summary>Статус — обязателен при полной замене.</summary>
    [Required]
    public TaskItemStatus? Status { get; set; }
    /// <summary>Идентификатор исполнителя.</summary>
    public int? AssignedToId { get; set; }
    /// <summary>Срок выполнения (должен быть в будущем).</summary>
    [FutureDate]
    public DateTime? DueDate { get; set; }
}

// ===================== v2 =====================

/// <summary>Задача (ответ API v2): есть Priority, нет Description.</summary>
public class TaskItemV2Dto
{
    /// <summary>Идентификатор задачи.</summary>
    public int Id { get; set; }
    /// <summary>Заголовок.</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary>Статус: ToDo, InProgress, Done.</summary>
    public TaskItemStatus Status { get; set; }
    /// <summary>Приоритет: Low, Medium, High.</summary>
    public TaskPriority Priority { get; set; }
    /// <summary>Идентификатор проекта.</summary>
    public int ProjectId { get; set; }
    /// <summary>Идентификатор исполнителя.</summary>
    public int? AssignedToId { get; set; }
    /// <summary>Имя исполнителя.</summary>
    public string? AssignedToUsername { get; set; }
    /// <summary>Срок выполнения.</summary>
    public DateTime? DueDate { get; set; }
    /// <summary>Дата создания (UTC).</summary>
    public DateTime CreatedAt { get; set; }
}

/// <summary>Данные для создания задачи (v2).</summary>
public class CreateTaskV2Dto
{
    /// <summary>Заголовок (минимум 5 символов).</summary>
    [Required, StringLength(200, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;
    /// <summary>Описание (сохраняется, но в ответах v2 не возвращается).</summary>
    [StringLength(2000)]
    public string? Description { get; set; }
    /// <summary>Статус. Если не указан — ToDo.</summary>
    public TaskItemStatus? Status { get; set; }
    /// <summary>Приоритет. Если не указан — Medium.</summary>
    public TaskPriority? Priority { get; set; }
    /// <summary>Идентификатор проекта.</summary>
    [Range(1, int.MaxValue)]
    public int ProjectId { get; set; }
    /// <summary>Идентификатор исполнителя.</summary>
    public int? AssignedToId { get; set; }
    /// <summary>Срок выполнения (должен быть в будущем).</summary>
    [FutureDate]
    public DateTime? DueDate { get; set; }
}

/// <summary>Данные для полного обновления задачи (v2).</summary>
public class UpdateTaskV2Dto
{
    /// <summary>Заголовок (минимум 5 символов).</summary>
    [Required, StringLength(200, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;
    /// <summary>Описание.</summary>
    [StringLength(2000)]
    public string? Description { get; set; }
    /// <summary>Статус — обязателен.</summary>
    [Required]
    public TaskItemStatus? Status { get; set; }
    /// <summary>Приоритет. Если не указан — не меняется.</summary>
    public TaskPriority? Priority { get; set; }
    /// <summary>Идентификатор исполнителя.</summary>
    public int? AssignedToId { get; set; }
    /// <summary>Срок выполнения (должен быть в будущем).</summary>
    [FutureDate]
    public DateTime? DueDate { get; set; }
}

/// <summary>Смена статуса задачи.</summary>
public class UpdateTaskStatusDto
{
    /// <summary>Новый статус.</summary>
    [Required]
    public TaskItemStatus? Status { get; set; }
}
