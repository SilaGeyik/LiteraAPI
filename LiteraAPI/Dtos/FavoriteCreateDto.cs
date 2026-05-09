namespace LiteraAPI.Models.DTOs
{
    public class FavoriteCreateDto
    {
        public string UserId { get; set; } = string.Empty;
        public int WorkId { get; set; }
    }
}