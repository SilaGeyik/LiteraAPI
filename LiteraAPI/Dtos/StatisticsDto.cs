using System;
using System.Collections.Generic;

namespace LiteraAPI.Models.DTOs
{
    public class UserStatisticsDto
    {
        public string Level { get; set; } = string.Empty;
        public double LevelProgress { get; set; }
        public string NextLevel { get; set; } = string.Empty;
        public int NextLevelTarget { get; set; }
        public int TotalQuizzes { get; set; }
        public int CorrectAnswers { get; set; }
        public int WrongAnswers { get; set; }
        public int FavoriteCount { get; set; }
        public double SuccessRate { get; set; }
        public List<CategoryStatDto> CategoryStats { get; set; } = new();
        public List<RecentActivityDto> RecentActivities { get; set; } = new();
        public TimeSpan TotalTimeSpent { get; set; }
        public int TotalQuestionsAnswered { get; set; }
        public int CurrentStreak { get; set; }
        public int BestStreak { get; set; }
    }

    public class CategoryStatDto
    {
        public string CategoryName { get; set; } = string.Empty;
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public double SuccessRate { get; set; }
    }

    public class RecentActivityDto
    {
        public int QuizId { get; set; }
        public string QuizName { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public DateTime Date { get; set; }
        public string TimeAgo { get; set; } = string.Empty;
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
    }
}