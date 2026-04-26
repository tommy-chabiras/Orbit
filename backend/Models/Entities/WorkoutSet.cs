namespace backend.Models.Entities
{
	public class WorkoutSet
	{
		public int Id { get; set; }
		
		public int WorkoutSessionId { get; set; }
		
		public int ExerciseId { get; set; }
		
		public int SetNumber { get; set; }
		
		public int Reps { get; set; }
		
		public decimal Weight { get; set; }
		
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
		
	}
}