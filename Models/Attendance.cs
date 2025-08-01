using InternManagementSystem.Models;

public class Attendance
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid InternId { get; set; }
    public Intern Intern { get; set; }

    public DateTime Date { get; set; }

    public bool IsPresent { get; set; }

    public string? Notes { get; set; }
}
