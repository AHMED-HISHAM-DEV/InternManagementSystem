using System.ComponentModel.DataAnnotations;

namespace InternManagementSystem.ViewModels
{
    public class TaskCommentViewModel
    {
        public Guid TaskId { get; set; }

        [Required]
        [StringLength(500)]
        public string Content { get; set; } = string.Empty;
    }
}