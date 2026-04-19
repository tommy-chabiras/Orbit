using backend.Models;
using backend.DTOs;

namespace backend.Services;

public interface ITodoService
{
    Task<List<Todo>> GetTodos(bool? isCompleted, bool? isArchived);
    Task<Todo?> GetTodo(int id);
    Task<Todo> CreateTodo(CreateTodoDto dto);
    Task<bool> UpdateTodo(int id, UpdateTodoDto dto);
    Task<bool> ToggleComplete(int id);
    Task<bool> ToggleArchive(int id);
    Task<bool> DeleteTodo(int id);
}