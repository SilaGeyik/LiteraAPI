using System.Threading.Tasks;
using LiteraAPI.Dtos;

namespace LiteraAPI.Services.Interfaces
{
    public interface IAuthService
    {
        Task<bool> Register(RegisterRequestDto dto);
        Task<string?> Login(LoginRequestDto dto);
    }
}
