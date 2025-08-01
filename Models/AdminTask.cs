using System;
using System.ComponentModel.DataAnnotations;

namespace InternManagementSystem.Models
{
    public class AdminTask
    {
        public Guid Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime AssignedAt { get; set; } = DateTime.Now;

        public Guid SupervisorId { get; set; }
        public Supervisor Supervisor { get; set; }

        public bool IsCompleted { get; set; } = false;
        public DateTime? CompletedAt { get; set; }
    }
}
