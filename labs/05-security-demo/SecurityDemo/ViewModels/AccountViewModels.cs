using System.ComponentModel.DataAnnotations;

namespace SecurityDemo.ViewModels;

public class RegisterViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, Display(Name = "Полное имя")]
    public string FullName { get; set; } = "";

    [Range(1, 120), Display(Name = "Возраст")]
    public int Age { get; set; } = 18;

    [Required, DataType(DataType.Password), Display(Name = "Пароль")]
    public string Password { get; set; } = "";

    [DataType(DataType.Password), Display(Name = "Повтор пароля")]
    [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
    public string ConfirmPassword { get; set; } = "";
}

public class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, DataType(DataType.Password), Display(Name = "Пароль")]
    public string Password { get; set; } = "";

    [Display(Name = "Запомнить меня")]
    public bool RememberMe { get; set; }
}

public record LoginDto(string Email, string Password);
