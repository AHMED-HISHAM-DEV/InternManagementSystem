using System.ComponentModel.DataAnnotations;
using InternManagementSystem.ViewModels;
namespace InternManagementSystem.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}