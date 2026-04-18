using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{


	
    [HttpGet]
    public IActionResult GetTodos()
    {
        var todos = new[]
        {
            new { id = 1, title = "Drink water", completed = false },
            new { id = 2, title = "Workout", completed = true }
        };

        return Ok(todos);
    }
}