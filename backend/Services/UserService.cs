using System.Security.Claims;
using backend.Data;
using backend.Models.Entities;

namespace backend.Services
{
	public class UserService(IHttpContextAccessor httpContextAccessor, AppDbContext context) : IUserService
	{
		private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
		private readonly AppDbContext _context = context;

		public ClaimsPrincipal User =>
			_httpContextAccessor.HttpContext?.User
			?? throw new Exception("No HttpContext available");

		public async Task<User> GetUserAsync()
		{
			var userId = UserId;
			var user = await _context.Users.FindAsync(userId);

			if (user == null)
				throw new UnauthorizedAccessException("User not found");

			return user;
		}

		public int UserId
		{
			get
			{
				var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

				if (userId == null)
					throw new UnauthorizedAccessException("User ID not found");

				return int.Parse(userId);
			}
		}

		public string TimeZoneId =>
			User.FindFirst("timezone")?.Value ?? "America/Toronto";
	}
}