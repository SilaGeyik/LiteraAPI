using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiteraAPI.Models
{
    public class Question
    {
        [Key]
        public int QuestionId { get; set; }

        [Required]
        public string Text { get; set; } = string.Empty;

        public string? OptionA { get; set; }
        public string? OptionB { get; set; }
        public string? OptionC { get; set; }
        public string? OptionD { get; set; }
        public string? OptionE { get; set; }

        public int CorrectAnswer { get; set; }

        public string? Explanation { get; set; }

        public string? Category { get; set; }

        public int Difficulty { get; set; } = 1;

        public int? AuthorId { get; set; }
        public int? WorkId { get; set; }

        [ForeignKey("AuthorId")]
        public Author? Author { get; set; }

        [ForeignKey("WorkId")]
        public Work? Work { get; set; }
    }
}