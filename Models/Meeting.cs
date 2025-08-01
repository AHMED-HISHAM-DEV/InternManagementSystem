using System.ComponentModel.DataAnnotations;

namespace InternManagementSystem.Models
{
    public class Meeting
    {
        public Guid Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public DateTime ScheduledAt { get; set; }

        public string? Location { get; set; }
        [Required]
        public Guid SupervisorId { get; set; }

        public Supervisor? Supervisor { get; set; }

        public string? Status { get; set; } // Pending, Accepted, Rejected
        public string? RejectionReason { get; set; }
    }
}
