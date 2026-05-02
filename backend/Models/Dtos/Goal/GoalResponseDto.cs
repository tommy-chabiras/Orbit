namespace backend.Models.Dtos.Goal
{
	public class GoalResponseDto
	{
		public int Id { get; set; }
		public string Title { get; set; } = string.Empty;
		public bool IsCompleted { get; set; }
		public int Order { get; set; }
		public List<GoalStepResponseDto> Steps { get; set; } = [];
	}

	public class GoalStepResponseDto
	{
		public int Id { get; set; }
		public string Title { get; set; } = string.Empty;
		public bool IsCompleted { get; set; }
		public int Order { get; set; }
	}
}