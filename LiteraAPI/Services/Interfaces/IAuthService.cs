using LiteraAPI.Models.DTOs;

namespace LiteraAPI.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> Login(LoginRequestDto dto);
        Task<bool> Register(RegisterRequestDto dto);
        Task<bool> DeleteAccount(string userId);
    }
}