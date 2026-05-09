using LiteraAPI.Models;
using System.Threading.Tasks;

namespace LiteraAPI.Services.Interfaces
{
    public interface IUserService
    {
        Task<User?> GetUserById(string userId);
        Task UpdateUser(User user);
        Task<(bool IsSuccess, string Message)> BuyJoker(string userId, string jokerType);

        Task<(bool IsSuccess, string Message)> GiveRewardJokers(string userId);
    }
}