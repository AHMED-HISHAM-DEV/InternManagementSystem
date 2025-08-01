using System;

namespace InternManagementSystem.Models
{
    public class TaskComment
    {
        public Guid Id { get; set; }

        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Guid InternId { get; set; }
        public Intern? Intern { get; set; }

        public Guid TaskId { get; set; }
        public TaskModel? Task { get; set; }
        public string? SupervisorResponse { get; set; }
        public DateTime? RespondedAt { get; set; }
    }
}
