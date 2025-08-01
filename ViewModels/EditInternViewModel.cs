using System;
using System.ComponentModel.DataAnnotations;

namespace InternManagementSystem.ViewModels
{
    public class EditInternViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Major is required.")]
        [StringLength(50, ErrorMessage = "Major cannot exceed 50 characters.")]
        public string Major { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = string.Empty;
    }
}