using System.ComponentModel.DataAnnotations;

namespace InternManagementSystem.ViewModels
{
    public class CommentViewModel
    {
        [Required(ErrorMessage = "⚠️ Please enter your comment.")]
        [StringLength(1000, ErrorMessage = "⚠️ Comment can't exceed 1000 characters.")]
        public string Content { get; set; } = string.Empty;
        [Required]
        public Guid TaskId { get; set; }
        


    }
}