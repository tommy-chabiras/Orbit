
using backend.Data;
using backend.Models.Dtos.Checklist;
using backend.Models.Entities;
using backend.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
	public class ChecklistService(AppDbContext context, ICurrentUserService currentUser, IActivityLogService activityLog) : IChecklistService
	{
		private readonly AppDbContext _context = context;
		private readonly ICurrentUserService _currentUser = currentUser;
		private readonly IActivityLogService _activityLog = activityLog;


		private (DateTime start, DateTime end) GetPeriod(Frequency frequency)
		{
			var now = DateTime.UtcNow;

			DateTime ToUtc(DateTime dt) => DateTime.SpecifyKind(dt, DateTimeKind.Utc);

			return frequency switch
			{
				Frequency.Daily =>
					(ToUtc(now.Date), ToUtc(now.Date.AddDays(1))),

				Frequency.Weekly =>
					(
						ToUtc(now.Date.AddDays(-(int)now.DayOfWeek)),
						ToUtc(now.Date.AddDays(7 - (int)now.DayOfWeek))
					),

				Frequency.Monthly =>
					(
						ToUtc(new DateTime(now.Year, now.Month, 1)),
						ToUtc(new DateTime(now.Year, now.Month, 1).AddMonths(1))
					),

				_ =>
					(ToUtc(now.Date), ToUtc(now.Date.AddDays(1)))
			};
		}
		private async Task<ChecklistEntryResponseDto> ToDto(ChecklistEntry entry)
		{
			var (start, end) = GetPeriod(entry.Frequency);

			var currentCount = await _context.ChecklistCompletions
				.CountAsync(c => c.ChecklistEntryId == entry.Id && c.CompletedAt >= start && c.CompletedAt < end);

			return new ChecklistEntryResponseDto
			{
				Id = entry.Id,
				Title = entry.Title,
				Description = entry.Description,
				Frequency = entry.Frequency,
				TargetCount = entry.TargetCount,
				CurrentCount = currentCount,
				IsComplete = currentCount >= entry.TargetCount,
				CreatedAt = entry.CreatedAt
			};
		}

		public async Task<List<ChecklistEntryResponseDto>> GetEntries()
		{
			var userId = _currentUser.UserId;

			var entries = await _context.ChecklistEntries
				.Where(e => e.UserId == userId)
				.OrderByDescending(e => e.CreatedAt)
				.ToListAsync();

			var result = new List<ChecklistEntryResponseDto>();
			foreach (var entry in entries)
			{
				result.Add(await ToDto(entry));
			}

			return result;
		}

		public async Task<ChecklistEntryResponseDto?> GetEntry(int id)
		{
			var userId = _currentUser.UserId;

			var entry = await _context.ChecklistEntries
				.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);

			return entry == null ? null : await ToDto(entry);
		}

		public async Task<ChecklistEntryResponseDto> CreateEntry(CreateChecklistEntryDto dto)
		{
			var entry = new ChecklistEntry
			{
				Title = dto.Title,
				Description = dto.Description,
				Frequency = dto.Frequency,
				TargetCount = dto.TargetCount,
				CreatedAt = DateTime.UtcNow,
				UserId = _currentUser.UserId
			};

			_context.ChecklistEntries.Add(entry);
			await _context.SaveChangesAsync();

			await _activityLog.Log(_currentUser.UserId, ActivityType.ChecklistEntry, entry.Id, LogAction.Created);

			return await ToDto(entry);

		}


		public async Task<bool> UpdateEntry(int id, UpdateChecklistEntryDto dto)
		{
			var entry = await _context.ChecklistEntries
				.FirstOrDefaultAsync(e => e.Id == id && e.UserId == _currentUser.UserId);

			if (entry == null) return false;

			if (dto.Title != null) entry.Title = dto.Title;
			if (dto.Description != null) entry.Description = dto.Description;
			if (dto.Frequency.HasValue) entry.Frequency = dto.Frequency.Value;
			if (dto.TargetCount.HasValue) entry.TargetCount = dto.TargetCount.Value;

			await _context.SaveChangesAsync();

			await _activityLog.Log(_currentUser.UserId, ActivityType.ChecklistEntry, entry.Id, LogAction.Updated);

			return true;
		}

		public async Task<bool> DeleteEntry(int id)
		{
			var entry = await _context.ChecklistEntries
				.FirstOrDefaultAsync(e => e.Id == id && e.UserId == _currentUser.UserId);
			if (entry == null) return false;

			_context.ChecklistEntries.Remove(entry);
			await _context.SaveChangesAsync();

			await _activityLog.Log(_currentUser.UserId, ActivityType.ChecklistEntry, id, LogAction.Deleted);


			return true;
		}

		public async Task<bool> LogCompletion(int id)
		{
			var entry = await _context.ChecklistEntries
				.FirstOrDefaultAsync(e => e.Id == id && e.UserId == _currentUser.UserId);

			if (entry == null) return false;

			var (start, end) = GetPeriod(entry.Frequency);

			var currentCount = await _context.ChecklistCompletions
				.CountAsync(c => c.ChecklistEntryId == id && c.CompletedAt >= start && c.CompletedAt < end);

			if (currentCount >= entry.TargetCount) return false;

			_context.ChecklistCompletions.Add(new ChecklistCompletion
			{
				ChecklistEntryId = id,
				UserId = _currentUser.UserId,
				CompletedAt = DateTime.UtcNow
			});

			await _context.SaveChangesAsync();

			await _activityLog.Log(_currentUser.UserId, ActivityType.ChecklistEntry, id, LogAction.Completed);

			return true;
		}

		public async Task<bool> RemoveLastCompletion(int id)
		{
			var entry = await _context.ChecklistEntries
				.FirstOrDefaultAsync(e => e.Id == id && e.UserId == _currentUser.UserId);
			if (entry == null) return false;

			var (start, end) = GetPeriod(entry.Frequency);

			var last = await _context.ChecklistCompletions
				.Where(c => c.ChecklistEntryId == id && c.CompletedAt >= start && c.CompletedAt < end)
				.OrderByDescending(c => c.CompletedAt)
				.FirstOrDefaultAsync();

			if (last == null) return false;

			_context.ChecklistCompletions.Remove(last);
			await _context.SaveChangesAsync();

			await _activityLog.Log(_currentUser.UserId, ActivityType.ChecklistEntry, id, LogAction.Incomplete);

			return true;
		}
	}
}