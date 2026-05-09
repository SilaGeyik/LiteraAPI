namespace LiteraAPI.Dtos
{
    public class AuthorUpdateDto
    {
        public int AuthorId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Period { get; set; }
    }
}