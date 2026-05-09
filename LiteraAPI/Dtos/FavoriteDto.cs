using System;

namespace LiteraAPI.Models.DTOs
{
    public class FavoriteDto
    {
        public int FavoriteId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int WorkId { get; set; }
        public string WorkTitle { get; set; } = string.Empty;
        public string? AuthorName { get; set; }
        public DateTime AddedDate { get; set; }
    }
}