using backend.Models.Enums;


namespace backend.Services
{
	public interface ITimeService
	{
		DateTime UtcNow { get; }
		DateTime LocalNow { get; }


		(DateTime startUtc, DateTime endUtc) GetPeriod(Frequency frequency);
		DateTime ToUtc(DateTime value);
		DateTime ToLocal(DateTime utc);
	}
}