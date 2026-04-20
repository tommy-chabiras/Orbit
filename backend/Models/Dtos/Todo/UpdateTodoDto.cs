namespace backend.Models.Dtos.Todo
{
	public class UpdateTodoDto
	{
	    public string? Title { get; set; }

	    public int? Priority { get; set; }

	    public string? Description { get; set; }

	    public bool? IsCompleted { get; set; }

	    public bool? IsArchived { get; set; }

	    public DateTime? Deadline { get; set; }
	}
}