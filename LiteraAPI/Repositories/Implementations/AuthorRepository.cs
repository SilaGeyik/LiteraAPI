using LiteraAPI.Data;
using LiteraAPI.Models;
using LiteraAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LiteraAPI.Repositories.Implementations
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly LiteraDbContext _context;

        public AuthorRepository(LiteraDbContext context)
        {
            _context = context;
        }

        public async Task<List<Author>> GetAllAuthors()
        {
            return await _context.Authors
                .Include(a => a.Works)
                .ToListAsync();
        }

        public async Task<Author?> GetAuthorById(int id)
        {
            return await _context.Authors
                .Include(a => a.Works)
                .FirstOrDefaultAsync(a => a.AuthorId == id);
        }
    }
}