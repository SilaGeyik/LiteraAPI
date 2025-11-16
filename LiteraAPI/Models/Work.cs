namespace LiteraAPI.Models
{
    public class Work
    {
        public int WorkId { get; set; }
        public int AuthorId { get; set; }
        public string WorkName { get; set; }
        public string Period { get; set; }
        public string Description { get; set; }

        public Author Author { get; set; }
        public List<Favorite> Favorites { get; set; }
        public List<MemberWorkVote> Votes { get; set; }
    }
}
