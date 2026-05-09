using LiteraAPI.Models;
using LiteraAPI.Models.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LiteraAPI.Services.Interfaces
{
    public interface IQuizResultService
    {
        Task<QuizResult> SaveQuizResult(string userId, string quizType, int score, int correctCount, int totalQuestions);
        Task<List<QuizResult>> GetUserResults(string userId);
        Task<UserStatsDto?> GetUserStatistics(string userId);
    }
}