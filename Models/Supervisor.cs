using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InternManagementSystem.Models
{
    public class Supervisor
    {
        public Guid Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public int ExperienceYears { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        public Guid UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        public ICollection<SupervisorTask> AssignedTasks { get; set; } = new List<SupervisorTask>();

		public ICollection<SupervisorRatings> SupervisorRatings { get; set; } = new HashSet<SupervisorRatings>();

	}
}
