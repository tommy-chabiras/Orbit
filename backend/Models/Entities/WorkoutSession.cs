namespace backend.Models.Entities
{
	public class WorkoutSession
	{
		public int Id { get; set; }

		public int UserId { get; set; }

		public DateTime Date { get; set; } = DateTime.UtcNow;

		public string? Notes { get; set; }

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

		public User User { get; set; } = null!;

		public ICollection<WorkoutExercise> Exercises { get; set; } = [];
	}
}