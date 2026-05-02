using backend.Data;
using backend.Models.Dtos.Goal;
using backend.Models.Entities;
using backend.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{

	public class GoalService(AppDbContext context, IUserService userService, IActivityLogService activityLog, ITimeService timeService) : IGoalService
	{
		private readonly AppDbContext _context = context;
		private readonly IUserService _userService = userService;
		private readonly IActivityLogService _activityLog = activityLog;
		private readonly ITimeService _timeService = timeService;


		public GoalResponseDto ToDto(Goal goal) => new GoalResponseDto
		{
			Id = goal.Id,
			Title = goal.Title,
			IsCompleted = goal.IsCompleted,
			Order = goal.Order,
			Steps = goal.Steps
				.OrderBy(s => s.Order)
				.Select(s => StepToDto(s))
				.ToList() ?? []
		};


		public GoalStepResponseDto StepToDto(GoalStep step) => new GoalStepResponseDto
		{
			Id = step.Id,
			Title = step.Title,
			IsCompleted = step.IsCompleted,
			Order = step.Order
		};

		private async Task<Goal?> GetGoalEntity(int id, int userId)
		{
			return await _context.Goals
				.Include(g => g.Steps)
				.FirstOrDefaultAsync(g => g.Id == id && g.UserId == userId);
		}

		private async Task<GoalStep?> GetGoalStepEntity(int goalId, int id, int userId)
		{
			return await _context.GoalSteps
				.FirstOrDefaultAsync(gs =>
					gs.Id == id &&
					gs.GoalId == goalId &&
					gs.Goal.UserId == userId);
		}

		public async Task<List<GoalResponseDto>> GetGoals()
		{
			var userId = _userService.UserId;

			var goals = await _context.Goals
				.Where(g => g.UserId == userId)
				.Include(g => g.Steps)
				.OrderBy(g => g.Order)
				.ToListAsync();

			return goals.Select(ToDto).ToList();
		}

		public async Task<GoalResponseDto?> GetGoal(int id)
		{
			var userId = _userService.UserId;

			var goal = await _context.Goals
				.Include(g => g.Steps)
				.FirstOrDefaultAsync(g => g.Id == id && g.UserId == userId);

			if (goal == null) return null;

			return ToDto(goal);
		}

		public async Task<GoalResponseDto> CreateGoal(CreateGoalDto dto)
		{
			var userId = _userService.UserId;

			var maxOrder = await _context.Goals
				.Where(g => g.UserId == userId)
				.MaxAsync(g => (int?)g.Order) ?? -1;

			var goal = new Goal
			{
				Title = dto.Title,
				UserId = userId,
				Order = maxOrder + 1
			};

			_context.Goals.Add(goal);
			await _context.SaveChangesAsync();

			await _activityLog.Log(userId, ActivityType.Goal, goal.Id, LogAction.Created);

			return ToDto(goal);
		}

		public async Task<bool> UpdateGoal(int id, UpdateGoalDto dto)
		{
			var userId = _userService.UserId;

			var goal = await GetGoalEntity(id, userId);
			if (goal == null) return false;

			goal.Title = dto.Title;

			await _context.SaveChangesAsync();
			await _activityLog.Log(userId, ActivityType.Goal, goal.Id, LogAction.Updated);

			return true;
		}

		public async Task<bool> DeleteGoal(int id)
		{
			var userId = _userService.UserId;

			var goal = await GetGoalEntity(id, userId);
			if (goal == null) return false;

			_context.Goals.Remove(goal);
			await _context.SaveChangesAsync();

			var goals = await _context.Goals
				.Where(g => g.UserId == userId)
				.OrderBy(g => g.Order)
				.ToListAsync();

			for (int i = 0; i < goals.Count; i++)
			{
				goals[i].Order = i;
			}

			await _context.SaveChangesAsync();

			await _activityLog.Log(userId, ActivityType.Goal, id, LogAction.Deleted);

			return true;
		}

		public async Task<bool> ToggleGoalComplete(int id)
		{
			var userId = _userService.UserId;

			var goal = await GetGoalEntity(id, userId);
			if (goal == null) return false;

			goal.IsCompleted = !goal.IsCompleted;

			foreach (var step in goal.Steps)
			{
				step.IsCompleted = goal.IsCompleted;
			}

			await _context.SaveChangesAsync();
			await _activityLog.Log(userId, ActivityType.Goal, id, LogAction.Updated);

			return true;
		}


		public async Task<GoalStepResponseDto?> GetGoalStep(int goalId, int id)
		{
			var userId = _userService.UserId;

			var step = await GetGoalStepEntity(goalId, id, userId);
			if (step == null) return null;

			return StepToDto(step);
		}

		public async Task<List<GoalStepResponseDto>> GetGoalSteps(int goalId)
		{
			var userId = _userService.UserId;

			var goal = await GetGoalEntity(goalId, userId);
			if (goal == null) return [];

			return goal.Steps
				.OrderBy(s => s.Order)
				.Select(StepToDto)
				.ToList();
		}

		public async Task<GoalStepResponseDto> CreateGoalStep(int goalId, CreateGoalStepDto dto)
		{
			var userId = _userService.UserId;

			var goal = await GetGoalEntity(goalId, userId);
			if (goal == null) throw new Exception("Goal not found");

			var maxOrder = await _context.GoalSteps
				.Where(gs => gs.GoalId == goalId)
				.MaxAsync(gs => (int?)gs.Order) ?? -1;

			var step = new GoalStep
			{
				Title = dto.Title,
				GoalId = goalId,
				Order = maxOrder + 1
			};

			_context.GoalSteps.Add(step);
			await _context.SaveChangesAsync();

			await _activityLog.Log(userId, ActivityType.GoalStep, step.Id, LogAction.Created);

			return StepToDto(step);
		}

		public async Task<bool> UpdateGoalStep(int goalId, int id, UpdateGoalStepDto dto)
		{
			var userId = _userService.UserId;

			var step = await GetGoalStepEntity(goalId, id, userId);
			if (step == null) return false;

			step.Title = dto.Title;

			await _context.SaveChangesAsync();
			await _activityLog.Log(userId, ActivityType.GoalStep, step.Id, LogAction.Updated);

			return true;
		}

		public async Task<bool> DeleteGoalStep(int goalId, int id)
		{
			var userId = _userService.UserId;

			var step = await GetGoalStepEntity(goalId, id, userId);
			if (step == null) return false;


			_context.GoalSteps.Remove(step);
			await _context.SaveChangesAsync();

			var steps = await _context.GoalSteps
				.Where(s => s.GoalId == goalId)
				.OrderBy(s => s.Order)
				.ToListAsync();

			for (int i = 0; i < steps.Count; i++)
			{
				steps[i].Order = i;
			}

			await _context.SaveChangesAsync();

			await _activityLog.Log(userId, ActivityType.GoalStep, id, LogAction.Deleted);

			return true;
		}

		public async Task<bool> ToggleGoalStepComplete(int goalId, int id)
		{
			var userId = _userService.UserId;

			var step = await GetGoalStepEntity(goalId, id, userId);
			if (step == null) return false;

			step.IsCompleted = !step.IsCompleted;

			await _context.SaveChangesAsync();
			await _activityLog.Log(userId, ActivityType.GoalStep, id, LogAction.Updated);

			return true;
		}


		public async Task UpdateGoalOrder(List<int> orderedIds)
		{
			var userId = _userService.UserId;

			var goals = await _context.Goals
				.Where(g => g.UserId == userId)
				.ToListAsync();

			for (int i = 0; i < orderedIds.Count; i++)
			{
				var goal = goals.FirstOrDefault(g => g.Id == orderedIds[i]);
				if (goal != null)
					goal.Order = i;
			}

			await _context.SaveChangesAsync();
		}

		public async Task UpdateGoalStepOrder(int goalId, List<int> orderedIds)
		{
			var userId = _userService.UserId;

			var goalExists = await _context.Goals
				.AnyAsync(g => g.Id == goalId && g.UserId == userId);

			if (!goalExists) return;


			var steps = await _context.GoalSteps
				.Where(s => s.GoalId == goalId)
				.OrderBy(s => s.Order)
				.ToListAsync();

			for (int i = 0; i < orderedIds.Count; i++)
			{
				var step = steps.FirstOrDefault(s => s.Id == orderedIds[i]);
				if (step != null)
					step.Order = i;
			}

			await _context.SaveChangesAsync();
		}

	}
}