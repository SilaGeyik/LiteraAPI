using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiteraAPI.Models
{
    public class MemberWorkVote
    {
        [Key]
        public int VoteId { get; set; }

        public string UserId { get; set; } = string.Empty;
        public int WorkId { get; set; }
        public int VoteValue { get; set; }
        public DateTime VotedDate { get; set; } = DateTime.Now;

        [ForeignKey("UserId")]
        public User? User { get; set; }

        [ForeignKey("WorkId")]
        public Work? Work { get; set; }
    }
}