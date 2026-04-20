using backend.Models.Enums;

namespace backend.Models.Dtos.Checklist
{
	public class UpdateChecklistEntryDto
	{
		public string? Title { get; set; }

		public string? Description { get; set; }

		public Frequency? Frequency { get; set; }
		
		public int? TargetCount { get; set; }
	}
}