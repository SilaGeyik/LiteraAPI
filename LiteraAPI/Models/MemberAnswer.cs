namespace LiteraAPI.Models
{
    public class MemberAnswer
    {
        public int MemberAnswerId { get; set; }
        public int UserId { get; set; }
        public int QuestionId { get; set; }
        public bool AnsweredCorrectly { get; set; }
        public DateTime Date {  get; set; }

        public User User { get; set; }
        public Question Question { get; set; }
    }
}
