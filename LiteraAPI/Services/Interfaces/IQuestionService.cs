using LiteraAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LiteraAPI.Services.Interfaces
{
    public interface IQuestionService
    {
        Task<List<Question>> GetAllQuestions();
        Task<List<Question>> GetQuestionsByCategory(string category);
        Task<Question?> GetQuestionById(int id);
        Task<Dictionary<string, int>> GetAllCategoryCounts();
        
        Task<List<Question>> GetQuizQuestions(string? category, int count, List<int> solvedIds);
    }
}