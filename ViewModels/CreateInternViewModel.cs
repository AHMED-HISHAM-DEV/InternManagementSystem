using System.ComponentModel.DataAnnotations;

namespace InternManagementSystem.ViewModels
{
    public class CreateInternViewModel
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        public string Major { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}