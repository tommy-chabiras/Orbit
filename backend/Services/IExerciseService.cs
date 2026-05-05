using backend.Models.Dtos.Exercise;

namespace backend.Services
{
    public interface IExerciseService
    {
        // Exercises
        Task<List<ExerciseResponseDto>> GetExercises();
        Task<ExerciseDetailResponseDto?> GetExercise(int id);
        Task<ExerciseResponseDto> CreateExercise(CreateExerciseDto dto);
        Task<bool> UpdateExercise(int id, UpdateExerciseDto dto);
        Task<bool> DeleteExercise(int id);
        Task UpdateOrder(List<int> orderedIds);

        // Sessions
        Task<WorkoutSessionSummaryDto?> CreateSession(int exerciseId, CreateWorkoutSessionDto dto);
        Task<bool> DeleteSession(int exerciseId, int sessionId);

        // Sets
        Task<WorkoutSetResponseDto?> AddSet(int exerciseId, int sessionId, CreateWorkoutSetDto dto);
        Task<bool> UpdateSet(int exerciseId, int sessionId, int setId, UpdateWorkoutSetDto dto);
        Task<bool> DeleteSet(int exerciseId, int sessionId, int setId);
    }
}