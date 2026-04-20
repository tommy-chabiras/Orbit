using backend.Models.Entities;
using backend.Models.Enums;

namespace backend.Services;

public interface IActivityLogService
{
    Task Log(int userId, ActivityType entityType, int entityId, LogAction action);
    Task<List<ActivityLog>> GetLogs(int userId, ActivityType? entityType = null);
}