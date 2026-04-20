using backend.Models.Enums;

namespace backend.Models.Entities
{
	public class ChecklistEntry
	{
	    public int Id { get; set; }

	    public int UserId { get; set; }

	    public string Title { get; set; } = string.Empty;

	    public string? Description { get; set; }

	    public Frequency Frequency { get; set; }

	    public int TargetCount { get; set; } = 1;

	    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

	    public DateTime? CompletedAt { get; set; }
	}


}