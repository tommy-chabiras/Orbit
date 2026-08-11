using backend.Data;
using backend.Models.Dtos.Exercise;
using backend.Models.Entities;
using backend.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
	public class ExerciseService(AppDbContext context, IUserService currentUser, IActivityLogService activityLog, ITimeService timeService) : IExerciseService
	{
		private readonly AppDbContext _context = context;
		private readonly IUserService _currentUser = currentUser;
		private readonly IActivityLogService _activityLog = activityLog;
		private readonly ITimeService _timeService = timeService;

		// Exercises
		public async Task<List<ExerciseResponseDto>> GetExercises()
		{
			var userId = _currentUser.UserId;

			return await _context.Exercises
				.Where(e => e.UserId == userId)
				.OrderBy(e => e.Order)
				.Select(e => new ExerciseResponseDto
				{
					Id = e.Id,
					Name = e.Name,
					Description = e.Description,
					Order = e.Order
				})
				.ToListAsync();
		}

		public async Task<ExerciseDetailResponseDto?> GetExerciseDetails(int id)
		{
			var userId = _currentUser.UserId;

			return await _context.Exercises
				.Where(e => e.Id == id && e.UserId == userId)
				.Select(e => new ExerciseDetailResponseDto
				{
					Id = e.Id,
					Name = e.Name,
					Description = e.Description,
					Sessions = e.WorkoutExercises
						.OrderByDescending(we => we.Session.Date)
						.Select(we => new WorkoutSessionSummaryDto
						{
							Id = we.Session.Id,
							Date = we.Session.Date,
							Notes = we.Notes,
							Sets = we.Sets
								.OrderBy(s => s.SetNumber)
								.Select(s => new WorkoutSetResponseDto
								{
									Id = s.Id,
									SetNumber = s.SetNumber,
									Reps = s.Reps,
									Weight = s.Weight
								}).ToList()
						}).ToList()
				})
				.FirstOrDefaultAsync();
		}

		public async Task<ExerciseResponseDto> CreateExercise(CreateExerciseDto dto)
		{
			var userId = _currentUser.UserId;

			var maxOrder = await _context.Exercises
				.Where(e => e.UserId == userId)
				.MaxAsync(e => (int?)e.Order) ?? -1;

			var exercise = new Exercise
			{
				Name = dto.Name,
				Description = dto.Description,
				UserId = userId,
				Order = maxOrder + 1,
				CreatedAt = DateTime.UtcNow
			};

			_context.Exercises.Add(exercise);
			await _context.SaveChangesAsync();
			await _activityLog.Log(userId, ActivityType.Exercise, exercise.Id, LogAction.Created);

			return new ExerciseResponseDto
			{
				Id = exercise.Id,
				Name = exercise.Name,
				Description = exercise.Description,
				Order = exercise.Order
			};
		}

		public async Task<bool> UpdateExercise(int id, UpdateExerciseDto dto)
		{
			var userId = _currentUser.UserId;

			var exercise = await _context.Exercises
				.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
			if (exercise == null) return false;

			exercise.Name = dto.Name;
			exercise.Description = dto.Description;

			await _context.SaveChangesAsync();
			await _activityLog.Log(userId, ActivityType.Exercise, exercise.Id, LogAction.Updated);

			return true;
		}

		public async Task<bool> DeleteExercise(int id)
		{
			var userId = _currentUser.UserId;

			var exercise = await _context.Exercises
				.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
			if (exercise == null) return false;

			_context.Exercises.Remove(exercise);
			await _context.SaveChangesAsync();

			var remaining = await _context.Exercises
				.Where(e => e.UserId == userId)
				.OrderBy(e => e.Order)
				.ToListAsync();

			for (int i = 0; i < remaining.Count; i++)
				remaining[i].Order = i;

			await _context.SaveChangesAsync();
			await _activityLog.Log(userId, ActivityType.Exercise, id, LogAction.Deleted);

			return true;
		}

		public async Task UpdateOrder(List<int> orderedIds)
		{
			var userId = _currentUser.UserId;

			var exercises = await _context.Exercises
				.Where(e => e.UserId == userId)
				.ToListAsync();

			for (int i = 0; i < orderedIds.Count; i++)
			{
				var exercise = exercises.FirstOrDefault(e => e.Id == orderedIds[i]);
				if (exercise != null) exercise.Order = i;
			}

			await _context.SaveChangesAsync();
		}

		// Sessions
		public async Task<WorkoutSessionSummaryDto?> CreateSession(int exerciseId)
		{
			var userId = _currentUser.UserId;

			var exercise = await _context.Exercises
				.FirstOrDefaultAsync(e => e.Id == exerciseId && e.UserId == userId);
			if (exercise == null) return null;

			var maxOrder = await _context.WorkoutExercises
				.Where(we => we.Session.UserId == userId)
				.MaxAsync(we => (int?)we.Order) ?? -1;

			var session = new WorkoutSession
			{
				UserId = userId,
				Date = DateTime.UtcNow,
				CreatedAt = DateTime.UtcNow
			};


			var workoutExercise = new WorkoutExercise
			{
				Session = session,
				ExerciseId = exerciseId,
				Order = maxOrder + 1
			};

			_context.WorkoutSessions.Add(session);
			_context.WorkoutExercises.Add(workoutExercise);
			await _context.SaveChangesAsync();

			await _activityLog.Log(userId, ActivityType.WorkoutSession, session.Id, LogAction.Created);

			return new WorkoutSessionSummaryDto
			{
				Id = session.Id,
				Date = session.Date,
				Notes = workoutExercise.Notes,
				Sets = []
			};
		}


		public async Task<WorkoutSessionSummaryDto?> GetOrCreateSession(int exerciseId)
		{
			var userId = _currentUser.UserId;
			var today = _timeService.LocalNow.Date;

			var exercise = await _context.Exercises
				.FirstOrDefaultAsync(e => e.Id == exerciseId && e.UserId == userId);
			if (exercise == null) return null;


			var sessions = await _context.WorkoutExercises
				.Include(we => we.Session)
				.Include(we => we.Sets)
				.Where(we =>
					we.ExerciseId == exerciseId &&
					we.Session.UserId == userId)
				.ToListAsync();

			var existing = sessions.FirstOrDefault(we =>
				_timeService.ToLocal(we.Session.Date).Date == today
			);

			if (existing != null)
			{
				return new WorkoutSessionSummaryDto
				{
					Id = existing.Session.Id,
					Date = _timeService.ToLocal(existing.Session.Date),
					Notes = existing.Notes,
					Sets = existing.Sets.OrderBy(s => s.SetNumber).Select(s => new WorkoutSetResponseDto
					{
						Id = s.Id,
						SetNumber = s.SetNumber,
						Reps = s.Reps,
						Weight = s.Weight
					}).ToList()
				};
			}

			var maxOrder = await _context.WorkoutExercises
				.Where(we => we.Session.UserId == userId)
				.MaxAsync(we => (int?)we.Order) ?? -1;

			var session = new WorkoutSession
			{
				UserId = userId,
				Date = DateTime.UtcNow,
				CreatedAt = DateTime.UtcNow
			};

			var workoutExercise = new WorkoutExercise
			{
				Session = session,
				ExerciseId = exerciseId,
				Order = maxOrder + 1
			};

			_context.WorkoutSessions.Add(session);
			_context.WorkoutExercises.Add(workoutExercise);

			await _context.SaveChangesAsync();

			await _activityLog.Log(userId, ActivityType.WorkoutSession, session.Id, LogAction.Created);

			return new WorkoutSessionSummaryDto
			{
				Id = session.Id,
				Date = _timeService.ToLocal(session.Date),
				Notes = workoutExercise.Notes,
				Sets = []
			};
		}

		public async Task<bool> DeleteSession(int exerciseId, int sessionId)
		{
			var userId = _currentUser.UserId;

			var session = await _context.WorkoutSessions
				.FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == userId);
			if (session == null) return false;

			_context.WorkoutSessions.Remove(session);
			await _context.SaveChangesAsync();

			await _activityLog.Log(userId, ActivityType.WorkoutSession, sessionId, LogAction.Deleted);

			return true;
		}

		// Sets
		public async Task<WorkoutSetResponseDto?> AddSet(int exerciseId, int sessionId, CreateWorkoutSetDto dto)
		{
			var userId = _currentUser.UserId;

			var workoutExercise = await _context.WorkoutExercises
				.Include(we => we.Session)
				.FirstOrDefaultAsync(we =>
					we.ExerciseId == exerciseId &&
					we.WorkoutSessionId == sessionId &&
					we.Session.UserId == userId);

			if (workoutExercise == null) return null;

			var setNumber = await _context.WorkoutSets
				.Where(s => s.WorkoutExerciseId == workoutExercise.Id)
				.MaxAsync(s => (int?)s.SetNumber) ?? 0;

			var set = new WorkoutSet
			{
				WorkoutExerciseId = workoutExercise.Id,
				SetNumber = setNumber + 1,
				Reps = dto.Reps,
				Weight = dto.Weight,
				CreatedAt = DateTime.UtcNow
			};

			_context.WorkoutSets.Add(set);
			await _context.SaveChangesAsync();

			await _activityLog.Log(userId, ActivityType.WorkoutSession, sessionId, LogAction.Updated);

			return new WorkoutSetResponseDto
			{
				Id = set.Id,
				SetNumber = set.SetNumber,
				Reps = set.Reps,
				Weight = set.Weight
			};
		}

		public async Task<bool> UpdateSet(int exerciseId, int sessionId, int setId, UpdateWorkoutSetDto dto)
		{
			var userId = _currentUser.UserId;

			var set = await _context.WorkoutSets
				.Include(s => s.WorkoutExercise)
					.ThenInclude(we => we.Session)
				.FirstOrDefaultAsync(s =>
					s.Id == setId &&
					s.WorkoutExercise.ExerciseId == exerciseId &&
					s.WorkoutExercise.WorkoutSessionId == sessionId &&
					s.WorkoutExercise.Session.UserId == userId);

			if (set == null) return false;

			set.Reps = dto.Reps;
			set.Weight = dto.Weight;

			await _context.SaveChangesAsync();
			await _activityLog.Log(userId, ActivityType.WorkoutSession, sessionId, LogAction.Updated);

			return true;
		}

		public async Task<bool> DeleteSet(int exerciseId, int sessionId, int setId)
		{
			var userId = _currentUser.UserId;

			var set = await _context.WorkoutSets
				.Include(s => s.WorkoutExercise)
					.ThenInclude(we => we.Session)
				.FirstOrDefaultAsync(s =>
					s.Id == setId &&
					s.WorkoutExercise.ExerciseId == exerciseId &&
					s.WorkoutExercise.WorkoutSessionId == sessionId &&
					s.WorkoutExercise.Session.UserId == userId);

			if (set == null) return false;

			_context.WorkoutSets.Remove(set);
			await _context.SaveChangesAsync();

			await _activityLog.Log(userId, ActivityType.WorkoutSession, sessionId, LogAction.Deleted);

			return true;
		}
	}
}