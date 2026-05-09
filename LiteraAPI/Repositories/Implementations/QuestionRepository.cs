using LiteraAPI.Data;
using LiteraAPI.Models;
using LiteraAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LiteraAPI.Repositories.Implementations
{
    public class QuestionRepository : IQuestionRepository
    {
        private readonly LiteraDbContext _context;

        public QuestionRepository(LiteraDbContext context)
        {
            _context = context;
        }

        
        public async Task<List<Question>> GetQuizQuestions(string? category, int count, List<int> solvedIds)
        {
            var query = _context.Questions.AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(category) && category != "mixed" && category != "daily")
            {
                query = query.Where(q => q.Category == category);
            }

            if (solvedIds != null && solvedIds.Any())
            {
                query = query.Where(q => !solvedIds.Contains(q.QuestionId));
            }

            return await query
                .OrderBy(r => Guid.NewGuid())
                .Take(count)
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetCategoryCounts()
        {
            return await _context.Questions
                .AsNoTracking()
                .Where(q => !string.IsNullOrEmpty(q.Category))
                .GroupBy(q => q.Category)
                .Select(g => new { Category = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Category!, x => x.Count);
        }

        public async Task<List<Question>> GetAllQuestions() =>
            await _context.Questions.AsNoTracking().ToListAsync();

        public async Task<List<Question>> GetQuestionsByCategory(string cat) =>
            await _context.Questions.AsNoTracking().Where(q => q.Category == cat).ToListAsync();

        public async Task<Question?> GetQuestionById(int id) =>
            await _context.Questions.FindAsync(id);
    }
}