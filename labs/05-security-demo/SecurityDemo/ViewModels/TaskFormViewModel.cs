using System.ComponentModel.DataAnnotations;

namespace SecurityDemo.ViewModels;

// Отдельная модель формы защищает от overposting (нельзя подменить UserId, Likes и т.д.)
public class TaskFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(100), Display(Name = "Название")]
    public string Title { get; set; } = "";

    [StringLength(500), Display(Name = "Описание")]
    public string Description { get; set; } = "";
}
