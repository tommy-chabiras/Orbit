using backend.Data;
using backend.Models.Entities;
using backend.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{

	public class ActivityLogService(AppDbContext context) : IActivityLogService
	{
		public async Task Log(int userId, ActivityType activityType, int activityId, LogAction action)
		{
			context.ActivityLogs.Add(new ActivityLog
			{
				UserId = userId,
				ActivityType = activityType,
				ActivityId = activityId,
				LogAction = action,
				CreatedAt = DateTime.UtcNow
			});
			await context.SaveChangesAsync();
		}

		public async Task<List<ActivityLog>> GetLogs(int userId, ActivityType? activityType = null)
		{
			var query = context.ActivityLogs.Where(l => l.UserId == userId);

			if (activityType.HasValue)
				query = query.Where(l => l.ActivityType == activityType.Value);

			return await query
				.OrderByDescending(l => l.CreatedAt)
				.ToListAsync();
		}
	}
}