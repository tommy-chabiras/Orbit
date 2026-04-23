using backend.Models.Enums;

namespace backend.Models.Dtos.Checklist
{
	public class ChecklistEntryResponseDto
	{
		public int Id { get; set; }
		
		public string Title { get; set; } = string.Empty;
		
		public string? Description { get; set; }
		
		public Frequency Frequency { get; set; }
		
		public int TargetCount { get; set; }
		
		public int CurrentCount { get; set; }
		
		public bool IsComplete { get; set; }
		
		public DateTime CreatedAt { get; set; }
		
		public int Order { get; set; }
	}
}