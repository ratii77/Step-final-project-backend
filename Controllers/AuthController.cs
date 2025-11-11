using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RATI_SHOP.Common;
using RATI_SHOP.DTOs.Auth.Requests;
using RATI_SHOP.Services.Auth;

namespace RATI_SHOP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService) => _authService = authService;

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest req)
        {
            var res = await _authService.Register(req);

            return StatusCode(res.Status, res);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest req)
        {
            var res = await _authService.Login(req);

            return StatusCode(res.Status, res);
        }

        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmail(VerifyEmailRequest req)
        {
            var res = await _authService.VerifyEmail(req);

            return StatusCode(res.Status, res);
        }

        [HttpGet("me"), Authorize]
        public async Task<IActionResult> GetUser()
        {
            int userId = this.GetUserId();

            var res = await _authService.GetUser(userId);

            return StatusCode(res.Status, res.Value);
        }
    }
}