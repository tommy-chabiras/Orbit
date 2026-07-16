using backend.Models.Dtos.Exercise;

namespace backend.Services
{
	public interface IExerciseService
	{
		// Exercises
		Task<List<ExerciseResponseDto>> GetExercises();
		Task<ExerciseDetailResponseDto?> GetExerciseDetails(int id);
		Task<ExerciseResponseDto> CreateExercise(CreateExerciseDto dto);
		Task<bool> UpdateExercise(int id, UpdateExerciseDto dto);
		Task<bool> DeleteExercise(int id);
		Task UpdateOrder(List<int> orderedIds);

		// Sessions
		Task<WorkoutSessionSummaryDto?> CreateSession(int exerciseId);
		Task<bool> DeleteSession(int exerciseId, int sessionId);
		Task<WorkoutSessionSummaryDto?> GetOrCreateSession(int exerciseId);



		// Sets
		Task<WorkoutSetResponseDto?> AddSet(int exerciseId, int sessionId, CreateWorkoutSetDto dto);
		Task<bool> UpdateSet(int exerciseId, int sessionId, int setId, UpdateWorkoutSetDto dto);
		Task<bool> DeleteSet(int exerciseId, int sessionId, int setId);
	}
}