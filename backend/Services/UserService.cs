using System.Security.Claims;

namespace backend.Services
{
	public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
	{
	    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

		public ClaimsPrincipal User =>
	        _httpContextAccessor.HttpContext?.User
	        ?? throw new Exception("No HttpContext available");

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
	}
}