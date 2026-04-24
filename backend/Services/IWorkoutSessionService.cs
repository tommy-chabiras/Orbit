using backend.Models.Dtos.Exercise;
using backend.Models.Entities;

namespace backend.Services
{
	public interface IWorkoutSessionService
	{
		Task<List<WorkoutSession>> GetSessions();
		Task<WorkoutSession?> GetSession(int id);
		Task<WorkoutSession> CreateSession(CreateWorkoutSessionDto dto);
		Task<bool> DeleteSession(int id);
		Task<List<WorkoutSet>> GetSets(int sessionId);
		Task<WorkoutSet> AddSet(int sessionId, CreateWorkoutSetDto dto);
		Task<bool> DeleteSet(int id);
	}
}