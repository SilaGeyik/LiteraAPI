namespace LiteraAPI.Models.DTOs
{
    public class QuizRequestDto
    {
        public string? Category { get; set; }
        public int Count { get; set; } = 10;
        public List<int> SolvedIds { get; set; } = new List<int>();
    }
}