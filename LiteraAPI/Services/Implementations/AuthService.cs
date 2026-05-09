using LiteraAPI.Models;
using LiteraAPI.Models.DTOs;
using LiteraAPI.Repositories.Interfaces;
using LiteraAPI.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;

namespace LiteraAPI.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly string _jwtKey;

        public AuthService(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _jwtKey = configuration["Jwt:Key"] ?? "SILA-GEYIK-LITERA-SUPER-SECRET-KEY-32-CHARS";
        }

        public async Task<bool> Register(RegisterRequestDto dto)
        {
            if (string.IsNullOrEmpty(dto.Email)) return false;

            var existingUser = await _userRepository.GetUserByEmail(dto.Email);
            if (existingUser != null) return false;

            var user = new User
            {
                UserId = Guid.NewGuid().ToString(),
                Name = !string.IsNullOrWhiteSpace(dto.FullName) ? dto.FullName : dto.UserName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                RegisterDate = DateTime.Now
            };

            await _userRepository.CreateUser(user);
            return true;
        }

        public async Task<LoginResponseDto?> Login(LoginRequestDto dto)
        {

            if (string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
                return null;

            var user = await _userRepository.GetUserByEmail(dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return null;

            return new LoginResponseDto
            {
                Token = GenerateJwtToken(user),
                UserId = user.UserId,
                UserName = user.Name,
                Email = user.Email
            };
        }

        public async Task<bool> DeleteAccount(string userId)
        {
            if (string.IsNullOrEmpty(userId)) return false;
            return await _userRepository.DeleteUser(userId);
        }

        private string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Name, user.Name)
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
            return token;
        }
    }
}