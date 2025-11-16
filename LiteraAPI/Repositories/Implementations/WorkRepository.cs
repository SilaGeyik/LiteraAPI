using LiteraAPI.Data;
using LiteraAPI.Models;
using LiteraAPI.Repositories.Interfaces;

namespace LiteraAPI.Repositories.Implementations
{
    public class WorkRepository : IWorkRepository
    {
        private readonly LiteraDbContext _context;
        public WorkRepository(LiteraDbContext context)
        {
            _context = context;
        }
        public IEnumerable<Work> GetAllWorks()
        {
            return _context.Works.ToList();
        }
        public Work GetWorkById(int id)
        {
            return _context.Works.FirstOrDefault(w => w.WorkId == id);
        }
    }
}