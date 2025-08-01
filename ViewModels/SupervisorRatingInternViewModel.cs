using InternManagementSystem.Models;

namespace InternManagementSystem.ViewModels
{
	public class SupervisorRatingInternViewModel
	{
		public int Rating { get; set; }
		public string? Comment { get; set; }
		public DateOnly RatingDate { get; set; }
		public Guid SupervisorId { get; set; }
		public Supervisor? Supervisor { get; set; }
		public Guid InternId { get; set; }
		public Intern? Intern { get; set; }
	}
}
