namespace backend.Models.Dtos.Exercise
{
	public class CreateExerciseDto
	{
		public string Name { get; set; } = string.Empty;
		public string? Description { get; set; }
	}
}