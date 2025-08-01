namespace InternManagementSystem.Models
{
	public class SupervisorRatings
	{
		public int Rating { get; set; } 

		public string? Comment { get; set; }

		public DateOnly RatingData { get; set; }

		public Guid SupervisorId { get; set; }
		public Supervisor? Supervisor { get; set; }
		public Guid InternId { get; set; }
		public Intern? Intern { get; set; }
	}
}
