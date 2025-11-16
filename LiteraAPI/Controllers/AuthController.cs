using LiteraAPI.Dtos;
using LiteraAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LiteraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto dto)
        {
            var result = await _authService.Register(dto);
            if (!result)
                return BadRequest("Bu kullanıcı zaten mevcut.");
            return Ok("Kayıt başarılı!");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto dto)
        {
            var token = await _authService.Login(dto);
            if (token == null)
                return Unauthorized("Kullanıcı adı veya şifre yanlış.");
            return Ok(token);
        }
    }
}
