using backend.Models.Enums;

namespace backend.Models.Dtos.Todo
{
	public class UpdateTodoDto
	{
	    public string? Title { get; set; }

	    public Priority? Priority { get; set; }

	    public string? Description { get; set; }

	    public bool? IsArchived { get; set; }
		
		public TodoStatus? Status { get; set; }

	    public DateTime? Deadline { get; set; }
	}
}