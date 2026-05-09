using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiteraAPI.Models
{
    public class Work
    {
        [Key]
        public int WorkId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Title { get; set; } = string.Empty;

        public int? AuthorId { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        public int? Year { get; set; }

        public double? AverageRating { get; set; }

        public int? RatingCount { get; set; }

        [ForeignKey("AuthorId")]
        public Author? Author { get; set; }

        public ICollection<Comment>? Comments { get; set; }
        public ICollection<Favorite>? Favorites { get; set; }

        
        // public ICollection<MemberWorkVote>? MemberWorkVotes { get; set; }
    }
}