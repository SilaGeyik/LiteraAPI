using Microsoft.EntityFrameworkCore;
using LiteraAPI.Data;
using LiteraAPI.Models;
using LiteraAPI.Repositories.Interfaces;

namespace LiteraAPI.Repositories.Implementations
{
    public class QuizResultRepository : IQuizResultRepository
    {
        private readonly LiteraDbContext _context;

        public QuizResultRepository(LiteraDbContext context)
        {
            _context = context;
        }

        public async Task<QuizResult> SaveQuizResult(QuizResult quizResult)
        {
            _context.QuizResults.Add(quizResult);
            await _context.SaveChangesAsync();
            return quizResult;
        }

        public async Task<List<QuizResult>> GetUserResults(string userId)
        {
            return await _context.QuizResults
                .Where(qr => qr.UserId == userId)
                .OrderByDescending(qr => qr.CompletedDate)
                .ToListAsync();
        }
    }
}