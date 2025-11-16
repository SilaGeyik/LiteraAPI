namespace LiteraAPI.Models
{
    public class Favorite
    {
        public int FavoriteId {  get; set; }
        public int UserId { get; set; }
        public int WorkId { get; set; }
        public DateTime Date { get; set; }

        public User User { get; set; }
        public Work Work { get; set; }
    }
}
