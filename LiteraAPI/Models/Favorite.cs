using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiteraAPI.Models
{
    public class Favorite
    {
        [Key]
        public int FavoriteId { get; set; }

        public string UserId { get; set; } = string.Empty;
        public int WorkId { get; set; }
        public DateTime AddedDate { get; set; } = DateTime.Now;

        [ForeignKey("UserId")]
        public User? User { get; set; }

        [ForeignKey("WorkId")]
        public Work? Work { get; set; }
    }
}