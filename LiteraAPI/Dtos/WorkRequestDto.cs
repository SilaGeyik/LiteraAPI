namespace LiteraAPI.Dtos
{
    public class WorkRequestDto
    {
        public string WorkName { get; set; } = string.Empty;
        public string Period { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int AuthorId { get; set; }
        public int? Year { get; set; }
    }
}