namespace LiteraAPI.Dtos
{
    public class WorkVoteDto
    {
        public string UserId { get; set; } = string.Empty;
        public int WorkId { get; set; }
        public int Score { get; set; }
    }
}