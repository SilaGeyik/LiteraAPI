namespace LiteraAPI.Models.DTOs
{
    public class UpdateCommentDto
    {
        public string CommentText { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string CurrentUserId { get; set; } = string.Empty;
    }
}