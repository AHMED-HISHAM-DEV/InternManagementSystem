using System;
using System.ComponentModel.DataAnnotations;

namespace InternManagementSystem.Models
{
    public class Admin
    {
        public Guid Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public Guid UserId { get; set; }
        public User User { get; set; }
    }
}
