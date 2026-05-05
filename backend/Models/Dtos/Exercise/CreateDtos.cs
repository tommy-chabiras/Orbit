namespace backend.Models.Dtos.Exercise
{
	public class CreateExerciseDto
	{
		public string Name { get; set; } = string.Empty;
		public string? Description { get; set; }
	}
	
	public class CreateWorkoutSessionDto
	{
		public DateTime? Date { get; set; }
		public string? Notes { get; set; }
	}

	public class CreateWorkoutSetDto
	{
		public int ExerciseId { get; set; }
		public int SetNumber { get; set; }
		public int Reps { get; set; }
		public decimal Weight { get; set; }
	}
}