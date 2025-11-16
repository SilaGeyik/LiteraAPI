namespace LiteraAPI.Models
{
    public class Author
    {
        public int AuthorId { get; set; }
        public string Name { get; set; }
        public string Period { get; set; }

        public ICollection<Work> Works { get; set; }
    }
}
