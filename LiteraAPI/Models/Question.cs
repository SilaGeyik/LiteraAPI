namespace LiteraAPI.Models
{
    public class Question
    { public int QuestionId { get; set; }
        public int AuthorId { get; set; }
        public string Text { get; set; }

        public Author Author { get; set; }
        public ICollection<Answer>Answers { get; set; }
    }
}
