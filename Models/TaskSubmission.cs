using System;

namespace InternManagementSystem.Models
{
    public class TaskSubmission
    {
        public Guid Id { get; set; }

        public string SubmissionUrl { get; set; } = string.Empty;

        public DateTime SubmittedAt { get; set; } = DateTime.Now;

        public Guid TaskId { get; set; } 
        public TaskModel Task { get; set; } 

        public Guid InternId { get; set; }
        public Intern? Intern { get; set; }

        public int? Rating { get; set; } 
        public string? EvaluationComment { get; set; }
    }
}