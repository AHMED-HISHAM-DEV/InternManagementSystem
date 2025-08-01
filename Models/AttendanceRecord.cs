using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InternManagementSystem.Models
{
    public class AttendanceRecord
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public DateTime Date { get; set; }

        public bool IsPresent { get; set; }

        public Guid InternId { get; set; }

        [ForeignKey("InternId")]
        public Intern Intern { get; set; }
    }
}
