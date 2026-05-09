using Microsoft.EntityFrameworkCore;
using LiteraAPI.Data;
using LiteraAPI.Models.DTOs;
using LiteraAPI.Services.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace LiteraAPI.Services.Implementations
{
    public class StatisticsService : IStatisticsService
    {
        private readonly LiteraDbContext _context;

        public StatisticsService(LiteraDbContext context)
        {
            _context = context;
        }

        public async Task<UserStatisticsDto> GetUserStatistics(string userId)
        {
            var quizResults = await _context.QuizResults
                .Where(qr => qr.UserId == userId)
                .ToListAsync();

            int totalQuizzes = quizResults.Count;
            int totalCorrect = quizResults.Sum(qr => qr.CorrectCount);
            int totalWrong = quizResults.Sum(qr => qr.TotalQuestions - qr.CorrectCount);
            int totalScore = quizResults.Sum(qr => qr.Score);

            double successRate = (totalCorrect + totalWrong) > 0
                ? (totalCorrect * 100.0 / (totalCorrect + totalWrong))
                : 0;

            var favoriteCount = await _context.Favorites
                .CountAsync(f => f.UserId == userId);

            var (level, nextLevel, levelProgress, nextLevelTarget) = CalculateLevel(totalScore);

            return new UserStatisticsDto
            {
                Level = level,
                LevelProgress = levelProgress,
                NextLevel = nextLevel,
                NextLevelTarget = nextLevelTarget,
                TotalQuizzes = totalQuizzes,
                CorrectAnswers = totalCorrect,
                WrongAnswers = totalWrong,
                FavoriteCount = favoriteCount,
                SuccessRate = successRate,
                CategoryStats = new System.Collections.Generic.List<CategoryStatDto>(),
                RecentActivities = new System.Collections.Generic.List<RecentActivityDto>(),
                TotalTimeSpent = TimeSpan.Zero,
                TotalQuestionsAnswered = totalCorrect + totalWrong,
                CurrentStreak = 0,
                BestStreak = 0
            };
        }

        private (string level, string nextLevel, double progress, int target) CalculateLevel(int totalScore)
        {
            if (totalScore >= 5000)
                return ("Edebiyat Efsanesi", "Zirve", 1.0, 5000);

            if (totalScore >= 3000)
            {
                double progress = (totalScore - 3000) / 2000.0; 
                return ("Üstat", "Edebiyat Efsanesi", progress, 5000);
            }

            if (totalScore >= 1500)
            {
                double progress = (totalScore - 1500) / 1500.0; 
                return ("Kitapkurdu", "Üstat", progress, 3000);
            }

            if (totalScore >= 500)
            {
                double progress = (totalScore - 500) / 1000.0; 
                return ("Okur", "Kitapkurdu", progress, 1500);
            }

            double baseProgress = totalScore / 500.0; 
            return ("Çırak", "Okur", baseProgress, 500);
        }
    }
}