namespace backend.Models.Entities
{
	public class Habit
	{
	    public int Id { get; set; }

	    public int UserId { get; set; }

	    public string Title { get; set; } = string.Empty;

	    public string? Description { get; set; }

	    public HabitFrequency Frequency { get; set; }

	    public int TargetCount { get; set; } = 1;

	    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	}

	public enum HabitFrequency
	{
	    Daily,
	    Weekly,
	    Monthly
	}
}