using System.Security.Claims;

namespace backend.Services
{
	public interface IUserService
	{
		int UserId { get; }
		string TimeZoneId { get; }
		ClaimsPrincipal User { get; }
	}
}