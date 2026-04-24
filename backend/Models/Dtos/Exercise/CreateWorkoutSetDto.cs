namespace backend.Models.Dtos.Exercise
{
	public class CreateWorkoutSetDto
	{
		public int ExerciseId { get; set; }
		public int SetNumber { get; set; }
		public int Reps { get; set; }
		public decimal Weight { get; set; }
	}
}