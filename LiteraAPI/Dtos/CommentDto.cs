using System;

namespace LiteraAPI.Dtos
{
    public class CommentDto
    {
        public int CommentId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int WorkId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserAvatar { get; set; } = string.Empty;
        public string CommentText { get; set; } = string.Empty;
        public int Rating { get; set; }
        public DateTime Date { get; set; }
        public bool IsOwn { get; set; }
    }
}