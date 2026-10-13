namespace backend.Models.Entities
{
	public class Exercise
	{
		public int Id { get; set; }

		public int UserId { get; set; }

		public string Name { get; set; } = string.Empty;

		public string? Description { get; set; }

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

		public int Order { get; set; }

		public bool IsDeleted { get; set; } = false;


		public ICollection<WorkoutExercise> WorkoutExercises { get; set; } = [];

	}
}