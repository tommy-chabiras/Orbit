namespace backend.Models.Dtos.Exercise
{
	public class UpdateExerciseDto
	{
		public string Name { get; set; } = string.Empty;
		public string? Description { get; set; }
	}

	public class UpdateWorkoutSessionDto
	{
		public DateTime? Date { get; set; }
		public string? Notes { get; set; }
		public List<CreateWorkoutSetDto> Sets { get; set; } = [];

	}

	public class UpdateWorkoutExerciseDto
	{
		public string? Notes { get; set; }
	}

	public class UpdateWorkoutSetDto
	{
		public int Reps { get; set; }
		public decimal Weight { get; set; }
	}
}