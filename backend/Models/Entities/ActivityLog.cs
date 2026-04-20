using backend.Models.Enums;

namespace backend.Models.Entities
{
	public class ActivityLog
	{
		public int Id { get; set; }

		public int UserId { get; set; }

		public ActivityType ActivityType { get; set; }

		public int ActivityId { get; set; }

		public LogAction LogAction { get; set; }

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	}
}