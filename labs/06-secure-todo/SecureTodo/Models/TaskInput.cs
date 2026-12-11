using System.ComponentModel.DataAnnotations;

namespace SecureTodo.Models;

/// <summary>Модель формы (Razor Pages) — не привязываем сущность напрямую (защита от overposting).</summary>
public class TaskInput
{
    [Required(ErrorMessage = "Введите название")]
    [StringLength(200, ErrorMessage = "Не более 200 символов")]
    [Display(Name = "Название")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Не более 2000 символов")]
    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Display(Name = "Выполнена")]
    public bool IsCompleted { get; set; }
}
