using System.ComponentModel.DataAnnotations;

namespace InternManagementSystem.ViewModels
{
    public class AttendanceNoteViewModel
    {
        [Required]
        [StringLength(500)]
        public string Note { get; set; } = string.Empty;
    }
}