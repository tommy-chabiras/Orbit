using backend.Models.Enums;

namespace backend.Services
{
	public class TimeService(IUserService currentUser) : ITimeService
	{
		private readonly IUserService _currentUser = currentUser;

		public DateTime UtcNow => DateTime.UtcNow;
		public DateTime LocalNow => ToLocal(UtcNow);

		public (DateTime startUtc, DateTime endUtc) GetPeriod(Frequency frequency)
		{
			var tzId = _currentUser.TimeZoneId;
			var tz = TimeZoneInfo.FindSystemTimeZoneById(tzId);

			var nowUtc = DateTime.UtcNow;
			var nowLocal = TimeZoneInfo.ConvertTimeFromUtc(nowUtc, tz);

			DateTime startLocal;
			DateTime endLocal;

			switch (frequency)
			{
				case Frequency.Daily:
					startLocal = nowLocal.Date;
					endLocal = startLocal.AddDays(1);
					break;

				case Frequency.Weekly:
					startLocal = nowLocal.Date.AddDays(-(int)nowLocal.DayOfWeek);
					endLocal = startLocal.AddDays(7);
					break;

				case Frequency.Monthly:
					startLocal = new DateTime(nowLocal.Year, nowLocal.Month, 1);
					endLocal = startLocal.AddMonths(1);
					break;

				default:
					startLocal = nowLocal.Date;
					endLocal = startLocal.AddDays(1);
					break;
			}

			var startUtc = TimeZoneInfo.ConvertTimeToUtc(startLocal, tz);
			var endUtc = TimeZoneInfo.ConvertTimeToUtc(endLocal, tz);

			return (startUtc, endUtc);
		}

		public DateTime ToLocal(DateTime utc)
		{
			var tzId = _currentUser.TimeZoneId;
			var tz = TimeZoneInfo.FindSystemTimeZoneById(tzId);

			return TimeZoneInfo.ConvertTimeFromUtc(
				DateTime.SpecifyKind(utc, DateTimeKind.Utc),
				tz
			);
		}


		public DateTime ToUtc(DateTime value)
		{
			var tzId = _currentUser.TimeZoneId;
			var tz = TimeZoneInfo.FindSystemTimeZoneById(tzId);

			var local = DateTime.SpecifyKind(value, DateTimeKind.Unspecified);

			return TimeZoneInfo.ConvertTimeToUtc(local, tz);
		}
	}
}