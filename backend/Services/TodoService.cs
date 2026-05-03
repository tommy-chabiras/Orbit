using backend.Data;
using backend.Models.Dtos.Todo;
using backend.Models.Entities;
using backend.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
	public class TodoService(AppDbContext context, IUserService currentUser, IActivityLogService activityLog, ITimeService timeService) : ITodoService
	{
		private readonly AppDbContext _context = context;
		private readonly IUserService _currentUser = currentUser;
		private readonly IActivityLogService _activityLog = activityLog;
		private readonly ITimeService _timeService = timeService;

		public async Task<List<Todo>> GetTodos(TodoStatus? status, bool? isArchived)
		{
			var userId = _currentUser.UserId;

			var query = _context.Todos.Where(t => t.UserId == userId);

			if (status.HasValue)
				query = query.Where(t => t.Status == status.Value);

			if (isArchived.HasValue)
				query = query.Where(t => t.IsArchived == isArchived.Value);

			return await query
				.OrderBy(t => t.Order)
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
				Status = TodoStatus.NotStarted,
				IsArchived = false,
				UserId = _currentUser.UserId,
			};

			_context.Todos.Add(todo);
			await _context.SaveChangesAsync();

			await _activityLog.Log(_currentUser.UserId, ActivityType.Todo, todo.Id, LogAction.Created);


			return todo;
		}

		public async Task<bool> UpdateTodo(int id, UpdateTodoDto dto)
		{
			var todo = await GetTodo(id);
			if (todo == null) return false;

			if (dto.Title != null) todo.Title = dto.Title;
			if (dto.Priority.HasValue) todo.Priority = (Priority)dto.Priority.Value;
			if (dto.Description != null) todo.Description = dto.Description;
			todo.Deadline = dto.Deadline.HasValue
				? DateTime.SpecifyKind(dto.Deadline.Value.Date, DateTimeKind.Utc)
				: null;
			if (dto.IsArchived.HasValue) todo.IsArchived = dto.IsArchived.Value;
			if (dto.Status.HasValue)
			{
				todo.Status = dto.Status.Value;
				todo.CompletedAt = dto.Status.Value == TodoStatus.Completed ? DateTime.UtcNow : null;
			}

			await _context.SaveChangesAsync();

			await _activityLog.Log(_currentUser.UserId, ActivityType.Todo, todo.Id, LogAction.Updated);


			return true;
		}

		public async Task<bool> UpdateStatus(int id, TodoStatus status)
		{
			var todo = await GetTodo(id);
			if (todo == null) return false;

			todo.Status = status;
			todo.CompletedAt = status == TodoStatus.Completed ? DateTime.UtcNow : null;

			await _context.SaveChangesAsync();

			var action = status == TodoStatus.Completed ? LogAction.Completed : LogAction.Incomplete;
			await _activityLog.Log(_currentUser.UserId, ActivityType.Todo, todo.Id, action);

			return true;
		}

		public async Task<bool> ToggleArchive(int id)
		{
			var todo = await GetTodo(id);
			if (todo == null) return false;

			todo.IsArchived = !todo.IsArchived;

			await _context.SaveChangesAsync();

			var action = todo.IsArchived ? LogAction.Archived : LogAction.Unarchived;
			await _activityLog.Log(_currentUser.UserId, ActivityType.Todo, todo.Id, action);

			return true;
		}

		public async Task<bool> DeleteTodo(int id)
		{
			var todo = await GetTodo(id);
			if (todo == null) return false;

			_context.Todos.Remove(todo);

			var remaining = await _context.Todos
				.Where(t => t.UserId == _currentUser.UserId && t.Id != id)
				.OrderBy(t => t.Order)
				.ToListAsync();

			for (int i = 0; i < remaining.Count; i++)
				remaining[i].Order = i;


			await _context.SaveChangesAsync();

			await _activityLog.Log(_currentUser.UserId, ActivityType.Todo, id, LogAction.Deleted);

			return true;
		}

		public async Task UpdateOrder(List<int> orderedIds)
		{
			var userId = _currentUser.UserId;
			var todos = await _context.Todos
				.Where(e => e.UserId == userId)
				.ToListAsync();

			for (int i = 0; i < orderedIds.Count; i++)
			{
				var todo = todos.FirstOrDefault(e => e.Id == orderedIds[i]);
				if (todo != null) todo.Order = i;
			}

			await _context.SaveChangesAsync();
		}
	}
}