namespace backend.Models.Entities
{
	public class User
	{
		public int Id { get; set; }

		public string Username { get; set; } = string.Empty;

		public string PasswordHash { get; set; } = string.Empty;

		public string TimeZoneId { get; set; } = "America/Toronto";



		public ICollection<Goal> Goals { get; set; } = [];
	}
}