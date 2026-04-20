using backend.Models.Enums;

namespace backend.Models.Dtos.Checklist
{
	public class CreateChecklistEntryDto
	{
		public string Title { get; set; } = string.Empty;

		public string? Description { get; set; }

		public Frequency Frequency { get; set; } = Frequency.Daily;
		
		public int TargetCount { get; set; } = 1;
	}
}