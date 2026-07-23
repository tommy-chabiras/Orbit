
using backend.Data;
using backend.Models.Dtos.Checklist;
using backend.Models.Entities;
using backend.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
	public class ChecklistService(AppDbContext context, IUserService currentUser, IActivityLogService activityLog, ITimeService timeService) : IChecklistService
	{
		private readonly AppDbContext _context = context;
		private readonly IUserService _currentUser = currentUser;
		private readonly IActivityLogService _activityLog = activityLog;
		private readonly ITimeService _timeService = timeService;


		private ChecklistEntryResponseDto ToDto(ChecklistEntry entry, int currentCount)
		{
			return new ChecklistEntryResponseDto
			{
				Id = entry.Id,
				Title = entry.Title,
				Description = entry.Description,
				Frequency = entry.Frequency,
				TargetCount = entry.TargetCount,
				CurrentCount = currentCount,
				IsComplete = currentCount >= entry.TargetCount,
				CreatedAt = _timeService.ToLocal(entry.CreatedAt)
			};
		}

		private ChecklistEntryResponseDto ToDto(ChecklistEntry entry, int currentCount, bool isComplete)
		{
			return new ChecklistEntryResponseDto
			{
				Id = entry.Id,
				Title = entry.Title,
				Description = entry.Description,
				Frequency = entry.Frequency,
				TargetCount = entry.TargetCount,
				CurrentCount = currentCount,
				IsComplete = isComplete,
				CreatedAt = _timeService.ToLocal(entry.CreatedAt)
			};
		}

		private Task<int> GetCompletionCountAsync(int userId, int entryId, DateTime startUtc, DateTime endUtc)
		{
			return _context.ChecklistCompletions
				.CountAsync(c =>
					c.UserId == userId &&
					c.ChecklistEntryId == entryId &&
					c.CompletedAt >= startUtc &&
					c.CompletedAt < endUtc
				);
		}

		public async Task<List<ChecklistEntryResponseDto>> GetEntries()
		{
			var userId = _currentUser.UserId;

			var entries = await _context.ChecklistEntries
				.Where(e => e.UserId == userId)
				.OrderBy(e => e.Order)
				.ToListAsync();

			if (!entries.Any())
				return new List<ChecklistEntryResponseDto>();

			var periods = entries.ToDictionary(
				e => e.Id,
				e => _timeService.GetPeriod(e.Frequency)
			);

			var minStart = periods.Min(p => p.Value.startUtc);
			var maxEnd = periods.Max(p => p.Value.endUtc);

			var completions = await _context.ChecklistCompletions
				.Where(c => c.UserId == userId &&
							c.CompletedAt >= minStart &&
							c.CompletedAt < maxEnd)
				.ToListAsync();

			var grouped = completions
				.GroupBy(c => c.ChecklistEntryId)
				.ToDictionary(g => g.Key, g => g.Count());

			return entries.Select(entry =>
			{
				var (start, end) = periods[entry.Id];

				var count = grouped.TryGetValue(entry.Id, out var c) ? c : 0;

				return ToDto(entry, count);
			}).ToList();
		}

		public async Task<ChecklistEntryResponseDto?> GetEntry(int id)
		{
			var userId = _currentUser.UserId;


			var entry = await _context.ChecklistEntries
				.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
			if (entry == null) return null;

			var (start, end) = _timeService.GetPeriod(entry.Frequency);
			var count = await GetCompletionCountAsync(userId, id, start, end);

			return ToDto(entry, count);
		}

		public async Task<ChecklistEntryResponseDto> CreateEntry(CreateChecklistEntryDto dto)
		{
			var maxOrder = await _context.ChecklistEntries
				.Where(e => e.UserId == _currentUser.UserId)
				.Select(e => (int?)e.Order)
				.MaxAsync() ?? -1;


			var entry = new ChecklistEntry
			{
				Title = dto.Title,
				Description = dto.Description,
				Frequency = dto.Frequency,
				TargetCount = dto.TargetCount,
				CreatedAt = DateTime.UtcNow,
				UserId = _currentUser.UserId,
				Order = maxOrder + 1
			};

			_context.ChecklistEntries.Add(entry);
			await _context.SaveChangesAsync();

			await _activityLog.Log(_currentUser.UserId, ActivityType.ChecklistEntry, entry.Id, LogAction.Created);

			return ToDto(entry, 0, false);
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
			var userId = _currentUser.UserId;

			var entry = await _context.ChecklistEntries
				.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
			if (entry == null) return false;

			_context.ChecklistEntries.Remove(entry);

			var entries = await _context.ChecklistEntries
				.Where(e => e.UserId == userId)
				.OrderBy(e => e.Order)
				.ToListAsync();

			for (int i = 0; i < entries.Count; i++)
			{
				entries[i].Order = i;
			}

			await _context.SaveChangesAsync();

			await _activityLog.Log(_currentUser.UserId, ActivityType.ChecklistEntry, id, LogAction.Deleted);


			return true;
		}

		public async Task<bool> LogCompletion(int id)
		{
			var entry = await _context.ChecklistEntries
				.FirstOrDefaultAsync(e => e.Id == id && e.UserId == _currentUser.UserId);

			if (entry == null) return false;

			var (start, end) = _timeService.GetPeriod(entry.Frequency);

			var currentCount = await GetCompletionCountAsync(_currentUser.UserId, id, start, end);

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

			var (start, end) = _timeService.GetPeriod(entry.Frequency);

			var currentCount = await GetCompletionCountAsync(
				_currentUser.UserId,
				id,
				start,
				end
			);

			if (currentCount <= 0)
				return false;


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


		public async Task UpdateOrder(List<int> orderedIds)
		{
			var userId = _currentUser.UserId;
			var entries = await _context.ChecklistEntries
				.Where(e => e.UserId == userId)
				.ToListAsync();

			for (int i = 0; i < orderedIds.Count; i++)
			{
				var entry = entries.FirstOrDefault(e => e.Id == orderedIds[i]);
				if (entry != null) entry.Order = i;
			}

			await _context.SaveChangesAsync();
		}


		public async Task<List<CalendarDayDto>> GetCalendar(int year)
		{
			var userId = _currentUser.UserId;
			var tzId = _currentUser.TimeZoneId;
			var tz = TimeZoneInfo.FindSystemTimeZoneById(tzId);

			var startLocal = new DateTime(year, 1, 1);
			var endLocal = startLocal.AddYears(1);

			var startOfYearUtc = TimeZoneInfo.ConvertTimeToUtc(startLocal, tz);
			var endOfYearUtc = TimeZoneInfo.ConvertTimeToUtc(endLocal, tz);

			var dailyEntries = await _context.ChecklistEntries
				.Where(e => e.UserId == userId && e.Frequency == Frequency.Daily)
				.ToListAsync();

			var completions = await _context.ChecklistCompletions
				.Where(c => c.UserId == userId &&
					c.CompletedAt >= startOfYearUtc &&
					c.CompletedAt < endOfYearUtc)
				.ToListAsync();


			var completionLookup = completions
				.GroupBy(c => new { c.ChecklistEntryId, Date = _timeService.ToLocal(c.CompletedAt).Date })
				.ToDictionary(g => g.Key, g => g.Count());


			var days = new List<CalendarDayDto>();

			for (var date = startLocal; date < endLocal; date = date.AddDays(1))
			{
				var itemsOnDate = dailyEntries
					.Where(e => e.CreatedAt.Date <= date.Date)
					.ToList();

				var totalItems = itemsOnDate.Count;

				var completedItems = 0;

				foreach (var entry in dailyEntries)
				{
					var count = completionLookup.GetValueOrDefault(
						new { ChecklistEntryId = entry.Id, Date = date.Date }, 0);

					if (count >= entry.TargetCount)
						completedItems++;
				}

				CalendarStatus status;
				if (totalItems == 0 || completedItems == 0)
					status = CalendarStatus.None;
				else if (completedItems < totalItems)
					status = CalendarStatus.Partial;
				else
					status = CalendarStatus.Complete;

				days.Add(new CalendarDayDto
				{
					Date = date,
					Status = status,
					TotalItems = totalItems,
					CompletedItems = completedItems
				});
			}


			foreach (var day in days.Where(d => d.Date.DayOfWeek == DayOfWeek.Monday))
			{
				var weekDays = days
					.Where(d => d.Date >= day.Date && d.Date < day.Date.AddDays(7))
					.ToList();

				if (weekDays.Count == 7 && weekDays.All(d => d.Status == CalendarStatus.Complete))
					foreach (var d in weekDays)
						d.Status = CalendarStatus.FullWeek;
			}


			for (int month = 1; month <= 12; month++)
			{
				var monthDays = days.Where(d => d.Date.Month == month).ToList();
				if (monthDays.All(d => d.Status == CalendarStatus.FullWeek || d.Status == CalendarStatus.Complete))
					foreach (var d in monthDays)
						d.Status = CalendarStatus.FullMonth;
			}

			return days;
		}

	}
}