using System.ComponentModel.DataAnnotations;

namespace Vitrina.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите название")]
    [StringLength(80, ErrorMessage = "Не более 80 символов")]
    [Display(Name = "Название")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Укажите описание")]
    [StringLength(200, ErrorMessage = "Не более 200 символов")]
    [Display(Name = "Описание")]
    public string Description { get; set; } = "";

    [Required(ErrorMessage = "Укажите категорию")]
    [Display(Name = "Категория (тег)")]
    public string Tag { get; set; } = "";

    [Required(ErrorMessage = "Выберите картинку")]
    [Display(Name = "Картинка")]
    public string Image { get; set; } = "placeholder.svg";

    [Range(0.01, 100000000, ErrorMessage = "Цена должна быть больше 0")]
    [Display(Name = "Цена")]
    public decimal Price { get; set; }

    [Range(0.01, 100000000, ErrorMessage = "Некорректная цена")]
    [Display(Name = "Старая цена (необязательно)")]
    public decimal? OldPrice { get; set; }

    [Range(0, 100000, ErrorMessage = "Остаток от 0 до 100000")]
    [Display(Name = "Остаток на складе")]
    public int Stock { get; set; }

    [Display(Name = "Хит продаж")]
    public bool IsHit { get; set; }

    public bool HasDiscount => OldPrice.HasValue && OldPrice.Value > Price;

    public int DiscountPercent => HasDiscount
        ? (int)Math.Round((OldPrice!.Value - Price) / OldPrice.Value * 100)
        : 0;
}
