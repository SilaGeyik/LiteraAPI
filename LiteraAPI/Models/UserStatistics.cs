using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiteraAPI.Models
{
    public class UserStatistics
    {
        [Key]
        [ForeignKey("User")]
        public string UserId { get; set; } = string.Empty;

        public int TotalQuizzes { get; set; }
        public int TotalCorrect { get; set; }
        public int TotalWrong { get; set; }
        public int TotalScore { get; set; }
        public int CurrentStreak { get; set; }
        public int BestStreak { get; set; }
        public DateTime? LastQuizDate { get; set; }

        public User? User { get; set; }
    }
}