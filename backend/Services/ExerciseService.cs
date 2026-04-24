using backend.Data;
using backend.Models.Dtos.Exercise;
using backend.Models.Entities;
using backend.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
	public class ExerciseService(AppDbContext context, UserService currentUser, IActivityLogService activityLog) : IExerciseService
	{
		private readonly AppDbContext _context = context;
		private readonly UserService _currentUser = currentUser;
		private readonly IActivityLogService _activityLog = activityLog;

		public async Task<List<Exercise>> GetExercises()
		{
			return await _context.Exercises
				.Where(e => e.UserId == _currentUser.UserId)
				.OrderBy(e => e.Order)
				.ToListAsync();
		}

		public async Task<Exercise?> GetExercise(int id)
		{
			return await _context.Exercises
				.FirstOrDefaultAsync(e => e.Id == id && e.UserId == _currentUser.UserId);
		}

		public async Task<Exercise> CreateExercise(CreateExerciseDto dto)
		{
			var exercise = new Exercise
			{
				Name = dto.Name,
				Description = dto.Description,
				UserId = _currentUser.UserId,
				CreatedAt = DateTime.UtcNow
			};

			_context.Exercises.Add(exercise);
			await _context.SaveChangesAsync();

			await _activityLog.Log(_currentUser.UserId, ActivityType.Exercise, exercise.Id, LogAction.Created);

			return exercise;
		}

		public async Task<bool> UpdateExercise(int id, CreateExerciseDto dto)
		{
			var exercise = await GetExercise(id);
			if (exercise == null) return false;

			exercise.Name = dto.Name;
			exercise.Description = dto.Description;

			await _context.SaveChangesAsync();

			await _activityLog.Log(_currentUser.UserId, ActivityType.Exercise, exercise.Id, LogAction.Updated);

			return true;
		}

		public async Task<bool> DeleteExercise(int id)
		{
			var exercise = await GetExercise(id);
			if (exercise == null) return false;

			_context.Exercises.Remove(exercise);
			
			var remaining = await _context.Exercises
				.Where(e => e.UserId == _currentUser.UserId)
				.OrderBy(e => e.Order)
				.ToListAsync();

			for (int i = 0; i < remaining.Count; i++)
				remaining[i].Order = i;

			await _context.SaveChangesAsync();

			await _activityLog.Log(_currentUser.UserId, ActivityType.Exercise, id, LogAction.Deleted);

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
	}
}