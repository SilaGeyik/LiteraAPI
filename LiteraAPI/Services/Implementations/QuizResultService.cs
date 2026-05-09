using LiteraAPI.Models;
using LiteraAPI.Models.DTOs;
using LiteraAPI.Repositories.Interfaces;
using LiteraAPI.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LiteraAPI.Services.Implementations
{
    public class QuizResultService : IQuizResultService
    {
        private readonly IQuizResultRepository _quizResultRepository;

        public QuizResultService(IQuizResultRepository quizResultRepository)
        {
            _quizResultRepository = quizResultRepository;
        }

        public async Task<QuizResult> SaveQuizResult(string userId, string quizType, int score, int correctCount, int totalQuestions)
        {
            var result = new QuizResult
            {
                UserId = userId,
                QuizType = quizType,
                Score = score,
                CorrectCount = correctCount,
                TotalQuestions = totalQuestions,
                CompletedDate = DateTime.Now
            };
            return await _quizResultRepository.SaveQuizResult(result);
        }

        public async Task<List<QuizResult>> GetUserResults(string userId)
        {
            return await _quizResultRepository.GetUserResults(userId);
        }

        public async Task<UserStatsDto?> GetUserStatistics(string userId)
        {
            var results = await _quizResultRepository.GetUserResults(userId);

            if (results == null || !results.Any())
            {
                return new UserStatsDto
                {
                    TotalQuizzes = 0,
                    TotalCorrect = 0,
                    TotalWrong = 0,
                    TotalScore = 0,
                    CurrentStreak = 0,
                    BestStreak = 0
                };
            }

            var totalCorrect = results.Sum(r => r.CorrectCount);
            var totalWrong = results.Sum(r => r.TotalQuestions - r.CorrectCount);
            var totalScore = results.Sum(r => r.Score);

            var dates = results
                .Select(r => r.CompletedDate.Date)
                .Distinct()
                .OrderBy(d => d)
                .ToList();

            int currentStreak = 0;
            int bestStreak = 0;
            DateTime? lastDate = null;

            foreach (var date in dates)
            {
                if (lastDate == null || (date - lastDate.Value).Days == 1)
                {
                    currentStreak++;
                }
                else if ((date - lastDate.Value).Days > 1)
                {
                    currentStreak = 1;
                }

                if (currentStreak > bestStreak)
                {
                    bestStreak = currentStreak;
                }
                lastDate = date;
            }

            return new UserStatsDto
            {
                TotalQuizzes = results.Count,
                TotalCorrect = totalCorrect,
                TotalWrong = totalWrong,
                TotalScore = totalScore,
                CurrentStreak = currentStreak,
                BestStreak = bestStreak
            };
        }
    }
}