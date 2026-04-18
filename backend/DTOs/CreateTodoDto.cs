using backend.Models;

namespace backend.DTOs;

public class CreateTodoDto
{
    public string Title { get; set; } = string.Empty;

    public Priority Priority { get; set; } = Priority.Low;

    public string? Description { get; set; }

    public DateTime? Deadline { get; set; }
}