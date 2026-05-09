using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiteraAPI.Models
{
    public class QuizResult
    {
        [Key]
        public int ResultId { get; set; }

        public string UserId { get; set; } = string.Empty;
        public string QuizType { get; set; } = string.Empty;
        public int Score { get; set; }
        public int CorrectCount { get; set; }
        public int TotalQuestions { get; set; }
        public DateTime CompletedDate { get; set; } = DateTime.Now;

        [ForeignKey("UserId")]
        public User? User { get; set; }
    }
}