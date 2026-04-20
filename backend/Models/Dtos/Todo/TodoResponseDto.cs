namespace backend.Models.Dtos.Todo
{
	public class TodoResponseDto
	{
		public int Id { get; set; }
	
		public string Title { get; set; } = string.Empty;
	
		public int Priority { get; set; }
	
		public string? Description { get; set; }
	
		public bool IsCompleted { get; set; }
	
		public bool IsArchived { get; set; }
	
		public DateTime CreatedAt { get; set; }
	
		public DateTime? CompletedAt { get; set; }
	
		public DateTime? Deadline { get; set; }
	
		public int UserId { get; set; }
	}
}