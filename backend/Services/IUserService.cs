using System.Security.Claims;
using backend.Models.Entities;

namespace backend.Services
{
	public interface IUserService
	{
		int UserId { get; }
		string TimeZoneId { get; }
		ClaimsPrincipal User { get; }
		Task<User> GetUserAsync();
	}
}