using System;
using System.ComponentModel.DataAnnotations;

namespace InternManagementSystem.Models
{
    public class User
    {
        public Guid Id { get; set; }

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public UserRole Role { get; set; }

        public Intern? Intern { get; set; }
        public Supervisor? Supervisor { get; set; }
        public Admin? Admin { get; set; }
    }
}
