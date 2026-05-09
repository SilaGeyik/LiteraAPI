using LiteraAPI.Data;
using LiteraAPI.Models;
using LiteraAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LiteraAPI.Repositories.Implementations
{
    public class WorkRepository : IWorkRepository
    {
        private readonly LiteraDbContext _context;

        public WorkRepository(LiteraDbContext context)
        {
            _context = context;
        }

        public async Task<List<Work>> GetAllWorks()
        {
            return await _context.Works
                .Include(w => w.Author)
                .ToListAsync();
        }

        public async Task<Work?> GetWorkById(int id)
        {
            return await _context.Works
                .Include(w => w.Author)
                .FirstOrDefaultAsync(w => w.WorkId == id);
        }

        public async Task<List<Work>> GetWorksByAuthor(int authorId)
        {
            return await _context.Works
                .Where(w => w.AuthorId == authorId)
                .Include(w => w.Author)
                .ToListAsync();
        }

        public async Task<Work> AddWork(Work work)
        {
            _context.Works.Add(work);
            await _context.SaveChangesAsync();
            return work;
        }

        public async Task<Work?> UpdateWork(Work work)
        {
            _context.Works.Update(work);
            await _context.SaveChangesAsync();
            return work;
        }

        public async Task<bool> DeleteWork(int id)
        {
            var work = await _context.Works.FindAsync(id);
            if (work == null) return false;

            _context.Works.Remove(work);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}