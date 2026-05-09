using System;

namespace LiteraAPI.Models.DTOs
{
    public class WorkDetailDto
    {
        public int WorkId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int? AuthorId { get; set; }
        public string? AuthorName { get; set; }
        public string? Description { get; set; }
        public int? Year { get; set; }
        public double? AverageRating { get; set; }
        public int? RatingCount { get; set; }
    }
}