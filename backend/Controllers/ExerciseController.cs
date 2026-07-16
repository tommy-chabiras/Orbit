using backend.Models.Dtos.Exercise;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
	[Authorize]
	[ApiController]
	[Route("api/exercises")]
	public class ExerciseController(IExerciseService exerciseService) : ControllerBase
	{
		private readonly IExerciseService _exerciseService = exerciseService;

		// Exercises
		[HttpGet]
		public async Task<ActionResult<List<ExerciseResponseDto>>> GetExercises()
		{
			return await _exerciseService.GetExercises();
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<ExerciseDetailResponseDto>> GetExerciseDetails(int id)
		{
			var exercise = await _exerciseService.GetExerciseDetails(id);
			if (exercise == null) return NotFound();
			return exercise;
		}

		[HttpPost]
		public async Task<ActionResult<ExerciseResponseDto>> CreateExercise([FromBody] CreateExerciseDto dto)
		{
			var exercise = await _exerciseService.CreateExercise(dto);
			return CreatedAtAction(nameof(GetExerciseDetails), new { id = exercise.Id }, exercise);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateExercise(int id, [FromBody] UpdateExerciseDto dto)
		{
			var success = await _exerciseService.UpdateExercise(id, dto);
			if (!success) return NotFound();
			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteExercise(int id)
		{
			var success = await _exerciseService.DeleteExercise(id);
			if (!success) return NotFound();
			return NoContent();
		}

		[HttpPut("order")]
		public async Task<IActionResult> UpdateOrder([FromBody] List<int> orderedIds)
		{
			await _exerciseService.UpdateOrder(orderedIds);
			return NoContent();
		}

		// Workout Sessions
		[HttpPost("{exerciseId}/sessions")]
		public async Task<ActionResult<WorkoutSessionSummaryDto>> CreateSession(int exerciseId)
		{
			var session = await _exerciseService.CreateSession(exerciseId);
			if (session == null) return NotFound();
			return Ok(session);
		}

		[HttpDelete("{exerciseId}/sessions/{sessionId}")]
		public async Task<IActionResult> DeleteSession(int exerciseId, int sessionId)
		{
			var success = await _exerciseService.DeleteSession(exerciseId, sessionId);
			if (!success) return NotFound();
			return NoContent();
		}

		[HttpGet("{exerciseId}/today")]
		public async Task<ActionResult<WorkoutSessionSummaryDto>> GetOrCreateSession(int exerciseId)
		{
			var session = await _exerciseService.GetOrCreateSession(exerciseId);
			if (session == null) return NotFound();
			return Ok(session);
		}


		// Sets
		[HttpPost("{exerciseId}/sessions/{sessionId}/sets")]
		public async Task<ActionResult<WorkoutSetResponseDto>> AddSet(int exerciseId, int sessionId, [FromBody] CreateWorkoutSetDto dto)
		{
			var set = await _exerciseService.AddSet(exerciseId, sessionId, dto);
			if (set == null) return NotFound();
			return Ok(set);
		}

		[HttpPut("{exerciseId}/sessions/{sessionId}/sets/{setId}")]
		public async Task<IActionResult> UpdateSet(int exerciseId, int sessionId, int setId, [FromBody] UpdateWorkoutSetDto dto)
		{
			var success = await _exerciseService.UpdateSet(exerciseId, sessionId, setId, dto);
			if (!success) return NotFound();
			return NoContent();
		}

		[HttpDelete("{exerciseId}/sessions/{sessionId}/sets/{setId}")]
		public async Task<IActionResult> DeleteSet(int exerciseId, int sessionId, int setId)
		{
			var success = await _exerciseService.DeleteSet(exerciseId, sessionId, setId);
			if (!success) return NotFound();
			return NoContent();
		}
	}
}