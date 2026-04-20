using backend.Data;
using backend.Models.Dtos.Todo;
using backend.Models.Entities;
using backend.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
	public class TodoService(AppDbContext context, ICurrentUserService currentUser) : ITodoService
	{
		private readonly AppDbContext _context = context;
		private readonly ICurrentUserService _currentUser = currentUser;

		public async Task<List<Todo>> GetTodos(bool? isCompleted, bool? isArchived)
		{
			var userId = _currentUser.UserId;

			var query = _context.Todos.Where(t => t.UserId == userId);

			if (isCompleted.HasValue)
				query = query.Where(t => t.IsCompleted == isCompleted.Value);

			if (isArchived.HasValue)
				query = query.Where(t => t.IsArchived == isArchived.Value);

			return await query
				.OrderByDescending(t => t.CreatedAt)
				.ToListAsync();
		}

		public async Task<Todo?> GetTodo(int id)
		{
			var userId = _currentUser.UserId;

			return await _context.Todos
				.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
		}

		public async Task<Todo> CreateTodo(CreateTodoDto dto)
		{
			var todo = new Todo
			{
				Title = dto.Title,
				Priority = Enum.IsDefined(dto.Priority)
					? (Priority)dto.Priority
					: Priority.Low,
				Description = dto.Description,
				Deadline = dto.Deadline,
				CreatedAt = DateTime.UtcNow,
				IsCompleted = false,
				IsArchived = false,
				UserId = _currentUser.UserId,
			};

			_context.Todos.Add(todo);
			await _context.SaveChangesAsync();

			return todo;
		}

		public async Task<bool> UpdateTodo(int id, UpdateTodoDto dto)
		{
			var todo = await GetTodo(id);
			if (todo == null) return false;

			if (dto.Title != null) todo.Title = dto.Title;
			if (dto.Priority.HasValue) todo.Priority = (Priority)dto.Priority.Value;
			if (dto.Description != null) todo.Description = dto.Description;
			if (dto.Deadline.HasValue) todo.Deadline = dto.Deadline;
			if (dto.IsArchived.HasValue) todo.IsArchived = dto.IsArchived.Value;
			if (dto.IsCompleted.HasValue)
			{
				todo.IsCompleted = dto.IsCompleted.Value;
				todo.CompletedAt = dto.IsCompleted.Value ? DateTime.UtcNow : null;
			}

			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<bool> ToggleComplete(int id)
		{
			var todo = await GetTodo(id);
			if (todo == null) return false;

			todo.IsCompleted = !todo.IsCompleted;
			todo.CompletedAt = todo.IsCompleted ? DateTime.UtcNow : null;

			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<bool> ToggleArchive(int id)
		{
			var todo = await GetTodo(id);
			if (todo == null) return false;

			todo.IsArchived = !todo.IsArchived;

			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<bool> DeleteTodo(int id)
		{
			var todo = await GetTodo(id);
			if (todo == null) return false;

			_context.Todos.Remove(todo);
			await _context.SaveChangesAsync();
			return true;
		}
	}
}