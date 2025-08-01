using System;
using System.ComponentModel.DataAnnotations;

namespace InternManagementSystem.ViewModels

{

    public class SubmitTaskViewModel
    {
        public Guid TaskId { get; set; }

        [Required(ErrorMessage = "Delivery link required")]
        [Display(Name = "Link Notion")]
        [Url(ErrorMessage = "You must enter a valid link")]
        public string SubmissionUrl { get; set; } = string.Empty;
    }
}
