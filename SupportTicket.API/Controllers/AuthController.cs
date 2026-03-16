using Microsoft.AspNetCore.Mvc;
using SupportTicket.API.DTOs;
using SupportTicket.API.Repositories;

namespace SupportTicket.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController:ControllerBase
    {
        private readonly AuthRepository _authRepo;
        public AuthController(AuthRepository authrepo)
        {
            _authRepo = authrepo;
        }

        [HttpPost("Login")]
        public async Task<IActionResult>Login(LoginRequestDto request)
        {
            var user = await _authRepo.Login(request.Username, request.Password);
            if (user == null)
            {
                Unauthorized("Invalid Username or Password");
            }

            var response = new LoginResponseDto
            {
                UserId = user.Id,
                Username = user.Username,
                Role = user.Role
            };
            return Ok(response);
        }
    }
}
