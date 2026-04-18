using backend.Data;
using backend.DTOs;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodosController(AppDbContext context) : ControllerBase
{

	private readonly AppDbContext _context = context;

	[HttpGet]
	public async Task<ActionResult<List<Todo>>> GetTodos()
	{
		return await _context.Todos
			.OrderByDescending(t => t.CreatedAt)
			.ToListAsync();
	}

	[HttpGet("{id}")]
	public async Task<ActionResult<Todo>> GetTodo(int id)
	{
		var todo = await _context.Todos.FindAsync(id);

		if (todo == null)
		{
			return NotFound();
		}
		return todo;
	}

	[HttpPost]
	public async Task<ActionResult<Todo>> CreateTodo(CreateTodoDto dto)
	{
		var todo = new Todo
		{
			Title = dto.Title,
			Priority = dto.Priority,
			Description = dto.Description,
			Deadline = dto.Deadline,
			CreatedAt = DateTime.UtcNow,
			IsCompleted = false,
			IsArchived = false
		};

		_context.Todos.Add(todo);
		await _context.SaveChangesAsync();

		return CreatedAtAction(nameof(GetTodo), new { id = todo.Id }, todo);
	}

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTodo(int id, UpdateTodoDto dto)
    {
        var todo = await _context.Todos.FindAsync(id);

        if (todo == null)
            return NotFound();

        if (dto.Title != null)
            todo.Title = dto.Title;

        if (dto.Priority.HasValue)
            todo.Priority = (Priority)dto.Priority.Value;

        if (dto.Description != null)
            todo.Description = dto.Description;

        if (dto.Deadline.HasValue)
            todo.Deadline = dto.Deadline;

        if (dto.IsArchived.HasValue)
            todo.IsArchived = dto.IsArchived.Value;

        if (dto.IsCompleted.HasValue)
        {
            todo.IsCompleted = dto.IsCompleted.Value;

            todo.CompletedAt = dto.IsCompleted.Value
                ? DateTime.UtcNow
                : null;
        }

        await _context.SaveChangesAsync();

        return NoContent();
    }

	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteTodo(int id)
	{
		var todo = await _context.Todos.FindAsync(id);

		if (todo == null)
			return NotFound();

		_context.Todos.Remove(todo);
		await _context.SaveChangesAsync();

		return NoContent();
	}
}