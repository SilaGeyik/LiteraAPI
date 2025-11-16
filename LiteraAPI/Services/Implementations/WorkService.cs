using LiteraAPI.Data;
using LiteraAPI.Models;
using LiteraAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LiteraAPI.Services
{
    public class WorkService : IWorkService
    {
        private readonly LiteraDbContext _context;

        public WorkService(LiteraDbContext context)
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

        public async Task<Work> AddWork(Work work)
        {
            _context.Works.Add(work);
            await _context.SaveChangesAsync();
            return work;
        }

        public async Task<bool> DeleteWork(int id)
        {
            var work = await _context.Works.FindAsync(id);
            if (work == null)
                return false;

            _context.Works.Remove(work);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<Work?> UpdateWork(int id, Work updatedWork)
        {
            var existingWork = await _context.Works.FindAsync(id);
            if (existingWork == null)
                return null;

            existingWork.WorkName = updatedWork.WorkName;
            existingWork.Period = updatedWork.Period;
            existingWork.Description = updatedWork.Description;
            existingWork.AuthorId = updatedWork.AuthorId;

            await _context.SaveChangesAsync();
            return existingWork;
        }

    }
}
