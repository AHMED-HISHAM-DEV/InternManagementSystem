// ViewModels/AdminTaskViewModel.cs
using InternManagementSystem.Models;
using System.ComponentModel.DataAnnotations;

public class AdminTaskViewModel
{
    [Required]
    public string Title { get; set; }

    public string Description { get; set; }

    [Required]
    public Guid SupervisorId { get; set; }

    public List<Supervisor> Supervisors { get; set; } = new();
}
