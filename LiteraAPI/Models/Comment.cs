using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiteraAPI.Models
{
    public class Comment
    {
        [Key]
        public int CommentId { get; set; }

        public string UserId { get; set; } = string.Empty;
        public int WorkId { get; set; }
        public string CommentText { get; set; } = string.Empty;
        public int Rating { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public int ReportCount { get; set; } = 0;

        [ForeignKey("UserId")]
        public User? User { get; set; }

        [ForeignKey("WorkId")]
        public Work? Work { get; set; }
    }
}