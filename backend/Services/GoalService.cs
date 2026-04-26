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

		public async Task<List<Goal>> GetGoals()
		{
			var user = await _userService.GetUserAsync();

			return await _context.Goals
				.Where(g => g.User == user)
				.OrderBy(g => g.Order)
				.ToListAsync();
		}

		public async Task<Goal?> GetGoal(int id)
		{
			var user = await _userService.GetUserAsync();

			return await _context.Goals
				.FirstOrDefaultAsync(g => g.Id == id && g.User == user);
		}

		public async Task<Goal> CreateGoal(CreateGoalDto dto)
		{
			var user = await _userService.GetUserAsync();

			var maxOrder = await _context.Goals
				.Where(g => g.User == user)
				.MaxAsync(g => (int?)g.Order) ?? -1;


			var goal = new Goal
			{
				Title = dto.Title,
				User = user,
				Order = maxOrder + 1
			};

			_context.Goals.Add(goal);
			await _context.SaveChangesAsync();
			await _activityLog.Log(user.Id, ActivityType.Goal, goal.Id, LogAction.Created);

			return goal;
		}

		public async Task<bool> UpdateGoal(int id, UpdateGoalDto dto)
		{
			var user = await _userService.GetUserAsync();

			var goal = await GetGoal(id);

			if (goal == null) return false;

			goal.Title = dto.Title;


			await _context.SaveChangesAsync();
			await _activityLog.Log(user.Id, ActivityType.Goal, goal.Id, LogAction.Updated);

			return true;
		}

		public async Task<bool> DeleteGoal(int id)
		{
			var user = await _userService.GetUserAsync();

			var goal = await GetGoal(id);
			if (goal == null) return false;

			_context.Goals.Remove(goal);
			await _context.SaveChangesAsync();


			var goals = await _context.Goals
				.Where(g => g.User == user && g.Id != id)
				.OrderBy(g => g.Order)
				.ToListAsync();

			for (int i = 0; i < goals.Count; i++)
			{
				goals[i].Order = i;
			}

			await _context.SaveChangesAsync();

			await _activityLog.Log(user.Id, ActivityType.Goal, id, LogAction.Deleted);

			return true;
		}

		public async Task<bool> ToggleGoalComplete(int id)
		{
			var user = await _userService.GetUserAsync();

			var goal = await GetGoal(id);
			if (goal == null) return false;

			goal.IsCompleted = !goal.IsCompleted;

			await _context.SaveChangesAsync();
			await _activityLog.Log(user.Id, ActivityType.Goal, id, LogAction.Updated);

			return true;
		}



		public async Task<List<GoalStep>> GetGoalSteps(int id)
		{
			var user = await _userService.GetUserAsync();

			var goal = await GetGoal(id);
			if (goal == null) return [];

			return await _context.GoalSteps
				.Where(gs => gs.Goal == goal)
				.OrderBy(gs => gs.Order)
				.ToListAsync();
		}

		public async Task<GoalStep> CreateGoalStep(int id, CreateGoalStepDto dto)
		{
			var user = await _userService.GetUserAsync();

			var goal = await GetGoal(id);
			if (goal == null) throw new Exception("Goal not found");


			var maxOrder = await _context.GoalSteps
				.Where(gs => gs.Goal == goal)
				.MaxAsync(gs => (int?)gs.Order) ?? -1;


			var goalStep = new GoalStep
			{
				Title = dto.Title,
				Goal = goal,
				Order = maxOrder + 1
			};

			_context.GoalSteps.Add(goalStep);
			await _context.SaveChangesAsync();
			await _activityLog.Log(user.Id, ActivityType.GoalStep, goalStep.Id, LogAction.Created);

			return goalStep;
		}

		public async Task<bool> UpdateGoalStep(int id, UpdateGoalStepDto dto)
		{
			var user = await _userService.GetUserAsync();

			var goalStep = await _context.GoalSteps
				.Include(gs => gs.Goal)
				.FirstOrDefaultAsync(gs => gs.Id == id && gs.Goal.User == user);

			if (goalStep == null) return false;

			goalStep.Title = dto.Title;


			await _context.SaveChangesAsync();
			await _activityLog.Log(user.Id, ActivityType.GoalStep, goalStep.Id, LogAction.Updated);

			return true;
		}

		public async Task<bool> DeleteGoalStep(int id)
		{
			var user = await _userService.GetUserAsync();

			var goalStep = await _context.GoalSteps
				.Include(gs => gs.Goal)
				.FirstOrDefaultAsync(gs => gs.Id == id && gs.Goal.User == user);
			if (goalStep == null) return false;

			_context.GoalSteps.Remove(goalStep);

			var goalSteps = await _context.GoalSteps
				.Include(gs => gs.Goal)
				.Where(gs => gs.Goal.User == user && gs.Id != id)
				.OrderBy(gs => gs.Order)
				.ToListAsync();

			for (int i = 0; i < goalSteps.Count; i++)
			{
				goalSteps[i].Order = i;
			}

			await _context.SaveChangesAsync();

			await _activityLog.Log(user.Id, ActivityType.GoalStep, id, LogAction.Deleted);

			return true;
		}

		public async Task<bool> ToggleGoalStepComplete(int id)
		{
			var user = await _userService.GetUserAsync();

			var goalStep = await _context.GoalSteps
				.Include(gs => gs.Goal)
				.FirstOrDefaultAsync(gs => gs.Id == id && gs.Goal.User == user);

			if (goalStep == null) return false;

			goalStep.IsCompleted = !goalStep.IsCompleted;


			await _context.SaveChangesAsync();
			await _activityLog.Log(user.Id, ActivityType.GoalStep, goalStep.Id, LogAction.Updated);

			return true;
		}


		public async Task UpdateGoalOrder(List<int> orderedIds)
		{
			var user = await _userService.GetUserAsync();

			var goals = await _context.Goals
				.Where(g => g.User == user)
				.ToListAsync();

			for (int i = 0; i < orderedIds.Count; i++)
			{
				var goal = goals.FirstOrDefault(g => g.Id == orderedIds[i]);
				if (goal != null) goal.Order = i;
			}

			await _context.SaveChangesAsync();
		}

		public async Task UpdateGoalStepOrder(List<int> orderedIds)
		{
			var user = await _userService.GetUserAsync();

			var steps = await _context.GoalSteps
				.Include(s => s.Goal)
				.Where(s => s.Goal.User == user)
				.ToListAsync();

			for (int i = 0; i < orderedIds.Count; i++)
			{
				var step = steps.FirstOrDefault(s => s.Id == orderedIds[i]);
				if (step != null) step.Order = i;
			}

			await _context.SaveChangesAsync();
		}

	}
}