using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LiteraAPI.Models
{
    public class Author
    {
        [Key]
        public int AuthorId { get; set; }

        [Required]
        [MaxLength(200)]
        public string AuthorName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Biography { get; set; }

        [MaxLength(100)]
        public string? Period { get; set; }

        public int? BirthYear { get; set; }

        public int? DeathYear { get; set; }
        public ICollection<Work>? Works { get; set; }
    }
}