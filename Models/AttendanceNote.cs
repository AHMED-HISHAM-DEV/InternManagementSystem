using System;

namespace InternManagementSystem.Models
{
    public class AttendanceNote
    {
        public Guid Id { get; set; }

        public string Note { get; set; } = string.Empty;

        public DateTime SubmittedAt { get; set; } = DateTime.Now;

        public Guid InternId { get; set; }
        public Intern? Intern { get; set; }
    }
}