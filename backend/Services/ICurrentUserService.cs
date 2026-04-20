using System.Security.Claims;

namespace backend.Services
{
	public interface ICurrentUserService
	{
	    int UserId { get; }
	    ClaimsPrincipal User { get; }
	}
}