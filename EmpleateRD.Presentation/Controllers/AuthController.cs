using EmpleateRD.Application.Dtos.Auth;
using EmpleateRD.Application.Services.Abstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmpleateRD.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        [Route("login")]
        public async Task<ActionResult<AuthResponse>> Login (LoginDto credentials)
        {
            var res = await _authService.Login(credentials);
            return Ok(res);
        }
        [HttpPost]
        [Route("register")]
        public async Task<ActionResult<AuthResponse>> Register (RegisterDto credentials)
        {
            var res = await _authService.Register(credentials);
            return Ok(res);
        }
    }
}
