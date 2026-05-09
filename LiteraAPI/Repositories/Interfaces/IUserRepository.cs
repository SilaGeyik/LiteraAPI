using LiteraAPI.Models;
using System.Threading.Tasks;

namespace LiteraAPI.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetUserById(string userId);         
        Task<User?> GetUserByEmail(string email);
        Task<User?> GetUserByEmailAndPassword(string email, string passwordHash);
        Task<User> CreateUser(User user);
        Task<bool> UpdateUser(User user);
       
        Task<bool> DeleteUser(string userId);
        
    }
}