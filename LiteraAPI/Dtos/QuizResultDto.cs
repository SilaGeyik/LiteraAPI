using System;

namespace LiteraAPI.Models.DTOs
{
    public class QuizResultDto
    {
        public int ResultId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string QuizType { get; set; } = string.Empty;
        public int Score { get; set; }
        public int CorrectCount { get; set; }
        public int TotalQuestions { get; set; }
        public DateTime CompletedDate { get; set; }
    }
}