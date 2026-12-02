using System.ComponentModel.DataAnnotations;

namespace TaskManagerApp.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Вкажіть email")]
        [EmailAddress(ErrorMessage = "Некоректний email")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Вкажіть пароль")]
        [MinLength(4, ErrorMessage = "Мінімум 4 символи")]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Повторіть пароль")]
        [Compare("Password", ErrorMessage = "Паролі не збігаються")]
        [DataType(DataType.Password)]
        [Display(Name = "Повторіть пароль")]
        public string ConfirmPassword { get; set; } = "";
    }
}
