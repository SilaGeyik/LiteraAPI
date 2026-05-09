using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiteraAPI.Models
{
    public class MemberAnswer
    {
        [Key]
        public int AnswerId { get; set; }

        public string UserId { get; set; } = string.Empty;
        public int QuestionId { get; set; }
        public int SelectedAnswer { get; set; }
        public bool IsCorrect { get; set; }
        public DateTime AnsweredDate { get; set; } = DateTime.Now;

        [ForeignKey("UserId")]
        public User? User { get; set; }

        [ForeignKey("QuestionId")]
        public Question? Question { get; set; }
    }
}