using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LiteraAPI.Models
{
    public class User
    {
        [Key]
        public string UserId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public DateTime RegisterDate { get; set; } = DateTime.Now;

        // --- PUAN VE JOKERLER (Null olamaz, varsayılan 0) ---
        public int Points { get; set; } = 0;
        public int FiftyFiftyJokerCount { get; set; } = 0;
        public int DoubleChanceJokerCount { get; set; } = 0;
        public int SkipJokerCount { get; set; } = 0; 

        // --- İLİŞKİLER ---
        public ICollection<Comment>? Comments { get; set; }
        public ICollection<Favorite>? Favorites { get; set; }
        public ICollection<QuizResult>? QuizResults { get; set; }
        public UserStatistics? Statistics { get; set; }
    }
}