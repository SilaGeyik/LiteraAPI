namespace LiteraAPI.Models.DTOs
{
    public class UserStatsDto
    {
        public int TotalQuizzes { get; set; }
        public int TotalCorrect { get; set; }
        public int TotalWrong { get; set; }
        public int TotalScore { get; set; }
        public int CurrentStreak { get; set; }
        public int BestStreak { get; set; }

        public double SuccessRate => (TotalCorrect + TotalWrong) > 0
            ? (TotalCorrect * 100.0 / (TotalCorrect + TotalWrong))
            : 0;
    }
}