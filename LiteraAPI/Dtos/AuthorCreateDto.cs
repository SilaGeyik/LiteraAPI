namespace LiteraAPI.Dtos
{
    public class AuthorCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Period { get; set; }
        public string? Biography { get; set; }
    }
}