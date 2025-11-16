namespace LiteraAPI.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }

        public DateTime RegisterDate { get; set; }

        public List<MemberAnswer> MemberAnswers { get; set; }
        public List<Favorite> Favorites { get; set; }
        public List<MemberWorkVote> WorkVotes { get; set; }
    }
}
