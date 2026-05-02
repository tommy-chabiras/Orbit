
namespace backend.Models.Entities
{
	public class GoalStep
	{
		public int Id { get; set; }

		public int GoalId { get; set; }

		public string Title { get; set; } = string.Empty;

		public bool IsCompleted { get; set; }

		public int Order { get; set; }

		public Goal Goal { get; set; } = null!;
	}

}