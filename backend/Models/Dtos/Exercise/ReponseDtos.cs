namespace backend.Models.Dtos.Exercise
{
	public class ExerciseResponseDto
	{
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public string? Description { get; set; }
		public int Order { get; set; }
	}

	public class ExerciseDetailResponseDto
	{
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public string? Description { get; set; }
		public List<WorkoutSessionSummaryDto> Sessions { get; set; } = [];
	}

	public class WorkoutSessionSummaryDto
	{
		public int Id { get; set; }
		public DateTime Date { get; set; }
		public string? Notes { get; set; }
		public List<WorkoutSetResponseDto> Sets { get; set; } = [];
	}

	public class WorkoutSetResponseDto
	{
		public int Id { get; set; }
		public int SetNumber { get; set; }
		public int Reps { get; set; }
		public decimal Weight { get; set; }
	}
}