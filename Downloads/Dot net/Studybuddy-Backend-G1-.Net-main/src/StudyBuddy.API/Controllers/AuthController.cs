using Microsoft.AspNetCore.Mvc;
using StudyBuddy.Core.Interfaces;
using StudyBuddy.Core.Models.Domain;
using StudyBuddy.Core.Models.DTOs.Requests;
using StudyBuddy.Core.Models.DTOs.Responses;
using System;
using System.Threading.Tasks;

namespace StudyBuddy.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                var user = new User
                {
                    Email = request.Email,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Role = request.Role
                };

                var token = await _authService.RegisterAsync(user, request.Password);

                return Ok(new AuthResponse
                {
                    Token = token,
                    Email = user.Email,
                    Role = user.Role
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var token = await _authService.LoginAsync(request.Email, request.Password);

            if (token == null)
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }

            // Ideally, fetch user to return role/email, but for now just token is fine or decode it on client.
            // But let's be nice and return what we can.
            // Since LoginAsync only returns token, we might want to refactor it to return a DTO or Tuple, 
            // but for now let's just return the token.

            return Ok(new AuthResponse
            {
                Token = token,
                Email = request.Email,
                Role = "Unknown" // We'd need to fetch user to get role if not in token response
            });
        }
    }
}
