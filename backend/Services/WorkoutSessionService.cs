using backend.Data;
using backend.Models.Dtos.Exercise;
using backend.Models.Entities;
using backend.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
	public class WorkoutSessionService(AppDbContext context, IUserService currentUser, IActivityLogService activityLog) : IWorkoutSessionService
	{
		private readonly AppDbContext _context = context;
		private readonly IUserService _currentUser = currentUser;
		private readonly IActivityLogService _activityLog = activityLog;

		public async Task<List<WorkoutSession>> GetSessions()
		{
			return await _context.WorkoutSessions
				.Where(s => s.UserId == _currentUser.UserId)
				.OrderByDescending(s => s.Date)
				.ToListAsync();
		}

		public async Task<WorkoutSession?> GetSession(int id)
		{
			return await _context.WorkoutSessions
				.FirstOrDefaultAsync(s => s.Id == id && s.UserId == _currentUser.UserId);
		}

		public async Task<WorkoutSession> CreateSession(CreateWorkoutSessionDto dto)
		{
			var session = new WorkoutSession
			{
				UserId = _currentUser.UserId,
				Date = dto.Date.HasValue
					? DateTime.SpecifyKind(dto.Date.Value, DateTimeKind.Utc)
					: DateTime.UtcNow,
				Notes = dto.Notes,
				CreatedAt = DateTime.UtcNow
			};

			_context.WorkoutSessions.Add(session);
			await _context.SaveChangesAsync();

			await _activityLog.Log(_currentUser.UserId, ActivityType.WorkoutSession, session.Id, LogAction.Created);

			return session;
		}

		public async Task<bool> DeleteSession(int id)
		{
			var session = await GetSession(id);
			if (session == null) return false;

			_context.WorkoutSessions.Remove(session);
			await _context.SaveChangesAsync();

			await _activityLog.Log(_currentUser.UserId, ActivityType.WorkoutSession, id, LogAction.Deleted);

			return true;
		}

		public async Task<List<WorkoutSet>> GetSets(int sessionId)
		{
			return await _context.WorkoutSets
				.Where(s => s.WorkoutSessionId == sessionId)
				.OrderBy(s => s.SetNumber)
				.ToListAsync();
		}

		public async Task<WorkoutSet> AddSet(int sessionId, CreateWorkoutSetDto dto)
		{
			var set = new WorkoutSet
			{
				WorkoutSessionId = sessionId,
				ExerciseId = dto.ExerciseId,
				SetNumber = dto.SetNumber,
				Reps = dto.Reps,
				Weight = dto.Weight,
				CreatedAt = DateTime.UtcNow
			};

			_context.WorkoutSets.Add(set);
			await _context.SaveChangesAsync();

			await _activityLog.Log(_currentUser.UserId, ActivityType.WorkoutSession, sessionId, LogAction.Updated);

			return set;
		}

		public async Task<bool> DeleteSet(int id)
		{
			var set = await _context.WorkoutSets.FindAsync(id);
			if (set == null) return false;

			_context.WorkoutSets.Remove(set);
			await _context.SaveChangesAsync();

			await _activityLog.Log(_currentUser.UserId, ActivityType.WorkoutSession, id, LogAction.Deleted);

			return true;
		}
	}
}