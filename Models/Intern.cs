using System.ComponentModel.DataAnnotations;

namespace InternManagementSystem.Models
{
    public class Intern
    {
        public Guid Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        public string Major { get; set; } = string.Empty;

        public DateTime JoinDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;
        public ICollection<TaskModel> Tasks { get; set; } = new List<TaskModel>();

        public Guid UserId { get; set; }
        public User? User { get; set; }
        public ICollection<TaskComment> TaskComments { get; set; } = new List<TaskComment>();
        public ICollection<AttendanceNote> AttendanceNotes { get; set; } = new List<AttendanceNote>();
       // public ICollection<TaskSubmission> Submissions { get; set; } = new List<TaskSubmission>();
        public ICollection<TaskSubmission> TaskSubmissions { get; set; } = new List<TaskSubmission>();
        public ICollection<SupervisorTask> AssignedTasks { get; set; } = new List<SupervisorTask>();
        public ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();

        public ICollection<SupervisorRatings> SupervisorRatings { get; set; } = new HashSet<SupervisorRatings>();
	}
}