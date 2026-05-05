namespace backend.Models.Entities
{
	public class WorkoutExercise
	{
		public int Id { get; set; }

		public int WorkoutSessionId { get; set; }

		public int ExerciseId { get; set; }

		public string? Notes { get; set; }

		public int Order { get; set; }


		public WorkoutSession Session { get; set; } = null!;
		public Exercise Exercise { get; set; } = null!;
		
		public ICollection<WorkoutSet> Sets { get; set; } = [];
	}
}