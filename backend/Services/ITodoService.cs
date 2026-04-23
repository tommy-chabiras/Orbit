using backend.Models.Dtos.Todo;
using backend.Models.Entities;
using backend.Models.Enums;


namespace backend.Services
{
	public interface ITodoService
	{
		Task<List<Todo>> GetTodos(TodoStatus? status, bool? isArchived);
		Task<Todo?> GetTodo(int id);
		Task<Todo> CreateTodo(CreateTodoDto dto);
		Task<bool> UpdateTodo(int id, UpdateTodoDto dto);
		Task<bool> UpdateStatus(int id, TodoStatus status);
		Task<bool> ToggleArchive(int id);
		Task<bool> DeleteTodo(int id);
		Task UpdateOrder(List<int> orderedIds);
	}
}