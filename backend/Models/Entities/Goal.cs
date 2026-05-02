
namespace backend.Models.Entities
{
	public class Goal
	{
		public int Id { get; set; }

		public string Title { get; set; } = string.Empty;

		public bool IsCompleted { get; set; } = false;

		public int Order { get; set; } = 0;

		public int UserId { get; set; }

		public User User { get; set; } = null!;

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

		public DateTime? CompletedAt { get; set; }

		public ICollection<GoalStep> Steps { get; set; } = [];
	}
}
