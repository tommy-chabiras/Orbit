using backend.Services;
using Microsoft.AspNetCore.Authorization;
using backend.Models.Dtos.Todo;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
	[Authorize]
	[ApiController]
	[Route("api/[controller]")]
	public class TodosController(ITodoService service) : ControllerBase
	{
	    private readonly ITodoService _service = service;

	    [HttpGet]
	    public async Task<ActionResult<List<TodoResponseDto>>> GetTodos(bool? isCompleted, bool? isArchived)
	    {
	        return await _service.GetTodos(isCompleted, isArchived);
	    }

	    [HttpGet("{id}")]
	    public async Task<ActionResult<TodoResponseDto>> GetTodo(int id)
	    {
	        var todo = await _service.GetTodo(id);
	        if (todo == null) return NotFound();

	        return todo;
	    }

	    [HttpPost]
	    public async Task<ActionResult<TodoResponseDto>> CreateTodo(CreateTodoDto dto)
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

	    [HttpPatch("{id}/toggle-complete")]
	    public async Task<IActionResult> ToggleComplete(int id)
	    {
	        var success = await _service.ToggleComplete(id);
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
	}
}