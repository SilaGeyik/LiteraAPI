using LiteraAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LiteraAPI.Repositories.Interfaces
{
    public interface IQuizResultRepository
    {
        Task<QuizResult> SaveQuizResult(QuizResult result);
        Task<List<QuizResult>> GetUserResults(string userId);
    }
}