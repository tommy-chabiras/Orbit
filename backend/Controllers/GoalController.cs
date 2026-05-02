using backend.Models.Dtos.Goal;
using backend.Models.Entities;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
	[Authorize]
	[ApiController]
	[Route("api/goals")]
	public class GoalController(IGoalService goalService) : ControllerBase
	{
		private readonly IGoalService _goalService = goalService;

		// Goals
		[HttpGet]
		public async Task<ActionResult<List<GoalResponseDto>>> GetGoals()
		{
			return await _goalService.GetGoals();
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<GoalResponseDto>> GetGoal(int id)
		{
			var goal = await _goalService.GetGoal(id);
			if (goal == null) return NotFound();
			return goal;
		}

		[HttpPost]
		public async Task<ActionResult<Goal>> CreateGoal([FromBody] CreateGoalDto dto)
		{
			var goal = await _goalService.CreateGoal(dto);
			return CreatedAtAction(nameof(GetGoal), new { id = goal.Id }, goal);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateGoal(int id, [FromBody] UpdateGoalDto dto)
		{
			var success = await _goalService.UpdateGoal(id, dto);
			if (!success) return NotFound();
			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteGoal(int id)
		{
			var success = await _goalService.DeleteGoal(id);
			if (!success) return NotFound();
			return NoContent();
		}

		[HttpPatch("{id}/toggle")]
		public async Task<IActionResult> ToggleGoalComplete(int id)
		{
			var success = await _goalService.ToggleGoalComplete(id);
			if (!success) return NotFound();
			return NoContent();
		}

		[HttpPut("order")]
		public async Task<IActionResult> UpdateGoalOrder([FromBody] List<int> orderedIds)
		{
			await _goalService.UpdateGoalOrder(orderedIds);
			return NoContent();
		}

		// Goal Steps
		[HttpGet("{goalId}/steps")]
		public async Task<ActionResult<List<GoalStepResponseDto>>> GetGoalSteps(int goalId)
		{
			return await _goalService.GetGoalSteps(goalId);
		}

		[HttpGet("{goalId}/steps/{id}")]
		public async Task<ActionResult<GoalStepResponseDto>> GetGoalStep(int goalId, int id)
		{
			var step = await _goalService.GetGoalStep(goalId, id);
			if (step == null) return NotFound();
			return step;
		}


		[HttpPost("{goalId}/steps")]
		public async Task<ActionResult<GoalStep>> CreateGoalStep(int goalId, [FromBody] CreateGoalStepDto dto)
		{
			var goalStep = await _goalService.CreateGoalStep(goalId, dto);
			return CreatedAtAction(
				nameof(GetGoalStep),
				new { goalId = goalId, id = goalStep.Id },
				goalStep
			);
		}

		[HttpPut("{goalId}/steps/{id}")]
		public async Task<IActionResult> UpdateGoalStep(int goalId, int id, [FromBody] UpdateGoalStepDto dto)
		{
			var success = await _goalService.UpdateGoalStep(goalId, id, dto);
			if (!success) return NotFound();
			return NoContent();
		}

		[HttpDelete("{goalId}/steps/{id}")]
		public async Task<IActionResult> DeleteGoalStep(int goalId, int id)
		{
			var success = await _goalService.DeleteGoalStep(goalId, id);
			if (!success) return NotFound();
			return NoContent();
		}

		[HttpPatch("{goalId}/steps/{id}/toggle")]
		public async Task<IActionResult> ToggleGoalStepComplete(int goalId, int id)
		{
			var success = await _goalService.ToggleGoalStepComplete(goalId, id);
			if (!success) return NotFound();
			return NoContent();
		}

		[HttpPut("{goalId}/steps/order")]
		public async Task<IActionResult> UpdateGoalStepOrder(int goalId, [FromBody] List<int> orderedIds)
		{
			await _goalService.UpdateGoalStepOrder(goalId, orderedIds);
			return NoContent();
		}
	}
}