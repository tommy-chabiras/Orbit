using backend.Models.Dtos.Exercise;
using backend.Models.Entities;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/exercises")]
    public class ExerciseController(IExerciseService exerciseService, IWorkoutSessionService workoutSessionService) : ControllerBase
    {
        private readonly IExerciseService _exerciseService = exerciseService;
        private readonly IWorkoutSessionService _workoutSessionService = workoutSessionService;

        // Exercises
        [HttpGet]
        public async Task<ActionResult<List<Exercise>>> GetExercises()
        {
            return await _exerciseService.GetExercises();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Exercise>> GetExercise(int id)
        {
            var exercise = await _exerciseService.GetExercise(id);
            if (exercise == null) return NotFound();
            return exercise;
        }

        [HttpPost]
        public async Task<ActionResult<Exercise>> CreateExercise([FromBody] CreateExerciseDto dto)
        {
            var exercise = await _exerciseService.CreateExercise(dto);
            return CreatedAtAction(nameof(GetExercise), new { id = exercise.Id }, exercise);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateExercise(int id, [FromBody] CreateExerciseDto dto)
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
		public async Task<IActionResult> UpdateOrder([FromBody], List<int> orderedIds)
		{
			await _exerciseService.UpdateOrder(orderedIds);
			return NoContent();
		}

        // Workout Sessions
        [HttpGet("sessions")]
        public async Task<ActionResult<List<WorkoutSession>>> GetSessions()
        {
            return await _workoutSessionService.GetSessions();
        }

        [HttpGet("sessions/{id}")]
        public async Task<ActionResult<WorkoutSession>> GetSession(int id)
        {
            var session = await _workoutSessionService.GetSession(id);
            if (session == null) return NotFound();
            return session;
        }

        [HttpPost("sessions")]
        public async Task<ActionResult<WorkoutSession>> CreateSession([FromBody] CreateWorkoutSessionDto dto)
        {
            var session = await _workoutSessionService.CreateSession(dto);
            return CreatedAtAction(nameof(GetSession), new { id = session.Id }, session);
        }

        [HttpDelete("sessions/{id}")]
        public async Task<IActionResult> DeleteSession(int id)
        {
            var success = await _workoutSessionService.DeleteSession(id);
            if (!success) return NotFound();
            return NoContent();
        }

        // Sets
        [HttpGet("sessions/{id}/sets")]
        public async Task<ActionResult<List<WorkoutSet>>> GetSets(int id)
        {
            return await _workoutSessionService.GetSets(id);
        }

        [HttpPost("sessions/{id}/sets")]
        public async Task<ActionResult<WorkoutSet>> AddSet(int id, [FromBody] CreateWorkoutSetDto dto)
        {
            var set = await _workoutSessionService.AddSet(id, dto);
            return Ok(set);
        }

        [HttpDelete("sessions/sets/{id}")]
        public async Task<IActionResult> DeleteSet(int id)
        {
            var success = await _workoutSessionService.DeleteSet(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}