namespace LiteraAPI.Models
{
    public class MemberWorkVote
    {
        public int MemberWorkVoteId { get; set; }
        public int UserId { get; set; }
        public int WorkId { get; set; }
        public int Score { get; set; }
        public DateTime Date {  get; set; }

        public User User { get; set; }
        public Work Work { get; set; }
    }
}
