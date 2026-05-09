using LiteraAPI.Models;
using LiteraAPI.Repositories.Interfaces;
using LiteraAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace LiteraAPI.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task UpdateUser(User user)
        {
            await _userRepository.UpdateUser(user);
        }

        public async Task<User?> GetUserById(string userId)
        {
            return await _userRepository.GetUserById(userId);
        }

        public async Task<(bool IsSuccess, string Message)> GiveRewardJokers(string userId)
        {
            var user = await _userRepository.GetUserById(userId);
            if (user == null) return (false, "Kullanıcı bulunamadı.");

            user.FiftyFiftyJokerCount += 1;
            user.DoubleChanceJokerCount += 1;
            user.SkipJokerCount += 1;

            await _userRepository.UpdateUser(user);
            return (true, "Ödül jokerleriniz başarıyla eklendi.");
        }

        public async Task<(bool IsSuccess, string Message)> BuyJoker(string userId, string jokerType)
        {
            var user = await _userRepository.GetUserById(userId);
            if (user == null) return (false, "Kullanıcı bulunamadı.");

            int fiftyFiftyPrice = 500;
            int doubleChancePrice = 750;
            int skipPrice = 400;

            if (jokerType == "FiftyFifty")
            {
                if (user.Points >= fiftyFiftyPrice)
                {
                    user.Points -= fiftyFiftyPrice;
                    user.FiftyFiftyJokerCount += 1;
                }
                else return (false, "Yetersiz puan.");
            }
            else if (jokerType == "DoubleChance")
            {
                if (user.Points >= doubleChancePrice)
                {
                    user.Points -= doubleChancePrice;
                    user.DoubleChanceJokerCount += 1;
                }
                else return (false, "Yetersiz puan.");
            }
            else if (jokerType == "Skip")
            {
                if (user.Points >= skipPrice)
                {
                    user.Points -= skipPrice;
                    user.SkipJokerCount += 1;
                }
                else return (false, "Yetersiz puan.");
            }
            else return (false, "Geçersiz joker türü.");

            await _userRepository.UpdateUser(user);
            return (true, "Satın alma işlemi başarılı.");
        }
    }
}