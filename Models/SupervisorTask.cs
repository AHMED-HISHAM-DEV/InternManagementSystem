using InternManagementSystem.Models;

public class SupervisorTask
{
    public Guid Id { get; set; }

    public Guid TaskId { get; set; }
    public TaskModel Task { get; set; }

    public Guid InternId { get; set; }
    public Intern Intern { get; set; }

    public Guid SupervisorId { get; set; }
    public Supervisor Supervisor { get; set; }

    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime AssignedAt { get; set; }

    public int? Rating { get; set; }
    public string? EvaluationComment { get; set; }

    public ICollection<TaskSubmission> Submissions { get; set; } = new List<TaskSubmission>();
}