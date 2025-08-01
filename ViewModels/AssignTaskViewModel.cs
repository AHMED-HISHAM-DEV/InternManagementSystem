using System.ComponentModel.DataAnnotations;
using InternManagementSystem.Models;

public class AssignTaskViewModel
{
    [Required]
    public List<Guid> InternIds { get; set; } = new();

    [Required]
    public string TaskTitle { get; set; } = string.Empty;

    public List<Intern>? Interns { get; set; }

}