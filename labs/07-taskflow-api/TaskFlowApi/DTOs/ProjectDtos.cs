using System.ComponentModel.DataAnnotations;

namespace TaskFlowApi.DTOs;

/// <summary>Проект (ответ API).</summary>
public class ProjectDto
{
    /// <summary>Идентификатор проекта.</summary>
    public int Id { get; set; }
    /// <summary>Название проекта.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Описание проекта.</summary>
    public string? Description { get; set; }
    /// <summary>Дата создания (UTC).</summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>Количество задач в проекте (вычисляется).</summary>
    public int TaskCount { get; set; }
}

/// <summary>Данные для создания проекта.</summary>
public class CreateProjectDto
{
    /// <summary>Название проекта (3–100 символов).</summary>
    [Required, StringLength(100, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;
    /// <summary>Описание проекта.</summary>
    [StringLength(2000)]
    public string? Description { get; set; }
}

/// <summary>Данные для полного обновления проекта.</summary>
public class UpdateProjectDto
{
    /// <summary>Название проекта (3–100 символов).</summary>
    [Required, StringLength(100, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;
    /// <summary>Описание проекта.</summary>
    [StringLength(2000)]
    public string? Description { get; set; }
}
