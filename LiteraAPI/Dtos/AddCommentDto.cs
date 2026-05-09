namespace LiteraAPI.Models.DTOs
{
    public class AddCommentDto
    {
        public string UserId { get; set; } = string.Empty;
        public int WorkId { get; set; }
        public string CommentText { get; set; } = string.Empty;
        public int Rating { get; set; }
    }
}