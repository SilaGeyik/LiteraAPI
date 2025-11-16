using LiteraAPI.Data;
using LiteraAPI.Models;
using LiteraAPI.Repositories.Interfaces;
using System.Linq;

namespace LiteraAPI.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly LiteraDbContext _context;

        public UserRepository(LiteraDbContext context)
        {
            _context = context;
        }

        public User GetByEmailAndPassword(string email, string password)
        {
            return _context.Users.FirstOrDefault(x => x.Email == email && x.PasswordHash == password);
        }
    }
}
