using LiteraAPI.Dtos;
using LiteraAPI.Models.DTOs;
using LiteraAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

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
            // Kayıt anında IAuthService üzerinden varsayılan 500 puan 
            // ve başlangıç jokerleri (2-1-2 şeklinde) tanımlanacak
            var result = await _authService.Register(dto);
            if (!result)
                return BadRequest("Bu kullanıcı zaten mevcut.");

            return Ok("Kayıt başarılı! Hoş geldin hediyelerin hesabına tanımlandı.");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto dto)
        {
            var token = await _authService.Login(dto);
            if (token == null)
                return Unauthorized("Kullanıcı adı veya şifre yanlış.");
            return Ok(token);
        }

        [HttpDelete("delete-account")]
        [Authorize]
        public async Task<IActionResult> DeleteAccount()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("Kullanıcı kimliği doğrulanamadı.");

            string userId = userIdClaim.Value;
            var result = await _authService.DeleteAccount(userId);

            if (!result)
                return NotFound("Kullanıcı bulunamadı veya silinemedi.");

            return Ok(new { message = "Hesap başarıyla silindi." });
        }
    }
}