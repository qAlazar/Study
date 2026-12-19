using System.ComponentModel.DataAnnotations;

namespace Study.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Введите email"), EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите пароль"), DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Введите имя"), MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите email"), EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите пароль"), MinLength(6, ErrorMessage = "Минимум 6 символов"), DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Подтвердите пароль"), DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}