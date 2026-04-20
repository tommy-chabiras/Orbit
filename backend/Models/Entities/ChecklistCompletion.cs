namespace backend.Models.Entities
{
	public class ChecklistCompletion
	{
		public int Id { get; set; }

		public int ChecklistEntryId { get; set; }

		public int UserId { get; set; }

		public DateTime CompletedAt { get; set; } = DateTime.UtcNow;

	}
}