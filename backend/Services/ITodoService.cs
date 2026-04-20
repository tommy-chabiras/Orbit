using backend.Models.Dtos.Todo;


namespace backend.Services
{
	public interface ITodoService
	{
	    Task<List<TodoResponseDto>> GetTodos(bool? isCompleted, bool? isArchived);
	    Task<TodoResponseDto?> GetTodo(int id);
	    Task<TodoResponseDto> CreateTodo(CreateTodoDto dto);
	    Task<bool> UpdateTodo(int id, UpdateTodoDto dto);
	    Task<bool> ToggleComplete(int id);
	    Task<bool> ToggleArchive(int id);
	    Task<bool> DeleteTodo(int id);
	}
}