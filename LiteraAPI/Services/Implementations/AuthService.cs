using BCrypt.Net;
using LiteraAPI.Data;
using LiteraAPI.Dtos;
using LiteraAPI.Models;
using LiteraAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LiteraAPI.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly LiteraDbContext _context;

        public AuthService(LiteraDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Register(RegisterRequestDto dto)
        {
            var exists = await _context.Users.AnyAsync(x => x.Email == dto.Email);
            if (exists)
                return false;

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                RegisterDate = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string?> Login(LoginRequestDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);
            if (user == null)
                return null;

            bool ok = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!ok)
                return null;

            // Şimdilik sadece test için string döndürüyorum sonra düzeltilecek
            return "LOGIN_OK";
        }
    }
}
