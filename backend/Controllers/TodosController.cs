using backend.Services;
using Microsoft.AspNetCore.Authorization;
using backend.Models.Dtos.Todo;
using backend.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using backend.Models.Enums;

namespace backend.Controllers
{
	[Authorize]
	[ApiController]
	[Route("api/todos")]
	public class TodosController(ITodoService service) : ControllerBase
	{
		private readonly ITodoService _service = service;

		[HttpGet]
		public async Task<ActionResult<List<Todo>>> GetTodos(TodoStatus? status, bool? isArchived)
		{
			return await _service.GetTodos(status, isArchived);
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<Todo>> GetTodo(int id)
		{
			var todo = await _service.GetTodo(id);
			if (todo == null) return NotFound();

			return todo;
		}

		[HttpPost]
		public async Task<ActionResult<Todo>> CreateTodo([FromBody] CreateTodoDto dto)
		{
			var todo = await _service.CreateTodo(dto);
			return CreatedAtAction(nameof(GetTodo), new { id = todo.Id }, todo);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateTodo(int id, UpdateTodoDto dto)
		{
			var success = await _service.UpdateTodo(id, dto);
			if (!success) return NotFound();

			return NoContent();
		}

		[HttpPatch("{id}/status")]
		public async Task<IActionResult> UpdateStatus(int id, [FromBody] TodoStatus status)
		{
			var success = await _service.UpdateStatus(id, status);
			if (!success) return NotFound();

			return NoContent();
		}

		[HttpPatch("{id}/toggle-archive")]
		public async Task<IActionResult> ToggleArchive(int id)
		{
			var success = await _service.ToggleArchive(id);
			if (!success) return NotFound();

			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteTodo(int id)
		{
			var success = await _service.DeleteTodo(id);
			if (!success) return NotFound();

			return NoContent();
		}

		[HttpPut("order")]
		public async Task<IActionResult> UpdateOrder([FromBody] List<int> orderedIds)
		{
			await _service.UpdateOrder(orderedIds);
			return NoContent();
		}
	}
}