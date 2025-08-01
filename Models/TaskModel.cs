using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InternManagementSystem.Models
{
    public class TaskModel
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public DateTime AssignedDate { get; set; } = DateTime.Now;
        public ICollection<Intern> Interns { get; set; } = new List<Intern>();

        public DateTime? DueDate { get; set; }

        public string? SubmissionUrl { get; set; }

        public bool IsSubmitted { get; set; } = false;

        public string? SupervisorComment { get; set; }

        public ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();
        public ICollection<TaskSubmission> Submissions { get; set; } = new List<TaskSubmission>();
        public ICollection<SupervisorTask> SupervisorTasks { get; set; } = new List<SupervisorTask>();
    }
}
