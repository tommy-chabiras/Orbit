using backend.Models.Enums;

namespace backend.Models.Dtos.Todo
{
	public class CreateTodoDto
	{
	    public string Title { get; set; } = string.Empty;

	    public Priority Priority { get; set; } = Priority.Low;

	    public string? Description { get; set; }

	    public DateTime? Deadline { get; set; }
	}
}