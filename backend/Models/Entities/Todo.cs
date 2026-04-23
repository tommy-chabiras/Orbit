using backend.Models.Enums;

namespace backend.Models.Entities
{
	public class Todo
	{
		public int Id { get; set; }

		public string Title { get; set; } = string.Empty;

		public Priority Priority { get; set; } = Priority.Low;

		public string? Description { get; set; }

		public TodoStatus Status { get; set; } = TodoStatus.NotStarted;

		public bool IsArchived { get; set; } = false;

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

		public DateTime? CompletedAt { get; set; }

		public DateTime? Deadline { get; set; }

		public int UserId { get; set; }

		public int Order { get; set; } = 0;
	}
}