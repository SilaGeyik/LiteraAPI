using LiteraAPI.Models;

namespace LiteraAPI.Repositories.Interfaces

{
    public interface IUserRepository
    {
        User GetByEmailAndPassword(string email, string password);
    }
}
