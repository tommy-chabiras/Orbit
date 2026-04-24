using backend.Models.Enums;

namespace backend.Models.Dtos.Checklist
{
	public class CalendarDayDto
	{
		public DateTime Date { get; set; }
		public CalendarStatus Status { get; set; }
		public int TotalItems { get; set; }
		public int CompletedItems { get; set; }
	}
}