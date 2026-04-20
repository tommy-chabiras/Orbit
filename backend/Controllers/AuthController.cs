

using backend.Data;
using backend.Models.Dtos.Auth;
using backend.Models.Entities;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class AuthController(AppDbContext context, PasswordService passwordService, AuthService authService) : ControllerBase
	{
	    private readonly AppDbContext _context = context;
	    private readonly PasswordService _passwordService = passwordService;
	    private readonly AuthService _authService = authService;

	    [HttpPost("register")]
	    public async Task<IActionResult> Register(RegisterDto dto)
	    {
	        var exists = await _context.Users
	            .AnyAsync(u => u.Username == dto.Username);

	        if (exists)
	            return BadRequest("Username already exists");

	        var user = new User
	        {
	            Username = dto.Username,
	            PasswordHash = _passwordService.Hash(dto.Password)
	        };

	        _context.Users.Add(user);
	        await _context.SaveChangesAsync();

	        var token = _authService.CreateToken(user);

	        return Ok(new AuthResponseDto { Token = token });
	    }

		[HttpPost("login")]
		public async Task<IActionResult> Login(LoginDto dto)
		{
			var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);

			if (user == null)
				return Unauthorized("Invalid Credentials");

			if (!_passwordService.Verify(dto.Password, user.PasswordHash))
				return Unauthorized("Invalid Credentials");
		
			var token = _authService.CreateToken(user);

			return Ok(new AuthResponseDto {Token = token});
		}

	}
}