using LiteraAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LiteraAPI.Repositories.Interfaces
{
    public interface IQuestionRepository
    {
        Task<List<Question>> GetAllQuestions();
        Task<List<Question>> GetQuestionsByCategory(string category);
        Task<Question?> GetQuestionById(int id);
        Task<Dictionary<string, int>> GetCategoryCounts();
       
        Task<List<Question>> GetQuizQuestions(string? category, int count, List<int> solvedIds);
    }
}