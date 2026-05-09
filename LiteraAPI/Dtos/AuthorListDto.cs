namespace LiteraAPI.Dtos
{
    public class AuthorListDto
    {
        public int AuthorId { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string? Period { get; set; }
    }
}
