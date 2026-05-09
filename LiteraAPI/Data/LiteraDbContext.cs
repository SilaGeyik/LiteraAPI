using Microsoft.EntityFrameworkCore;
using LiteraAPI.Models;

namespace LiteraAPI.Data
{
    public class LiteraDbContext : DbContext
    {
        public LiteraDbContext(DbContextOptions<LiteraDbContext> options) : base(options)
        {
        }

        // ==================== TABLOLAR ====================
        public DbSet<User> Users { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Work> Works { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<QuizResult> QuizResults { get; set; }
        public DbSet<UserStatistics> UserStatistics { get; set; }
        public DbSet<MemberWorkVote> MemberWorkVotes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ==================== USER ====================
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.Name).IsUnique();
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.RegisterDate).HasDefaultValueSql("GETDATE()");
            });

            // ==================== AUTHOR ====================
            modelBuilder.Entity<Author>(entity =>
            {
                entity.HasKey(e => e.AuthorId);
                entity.Property(e => e.AuthorName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Biography).HasMaxLength(500);
                entity.Property(e => e.Period).HasMaxLength(100);
            });

            // ==================== WORK ====================
            modelBuilder.Entity<Work>(entity =>
            {
                entity.HasKey(e => e.WorkId);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.HasOne(e => e.Author)
                    .WithMany(a => a.Works)
                    .HasForeignKey(e => e.AuthorId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ==================== QUESTION ====================
            modelBuilder.Entity<Question>(entity =>
            {
                entity.HasKey(e => e.QuestionId);
                entity.Property(e => e.Text).IsRequired();
                entity.Property(e => e.OptionA).HasMaxLength(500);
                entity.Property(e => e.OptionB).HasMaxLength(500);
                entity.Property(e => e.OptionC).HasMaxLength(500);
                entity.Property(e => e.OptionD).HasMaxLength(500);
                entity.Property(e => e.OptionE).HasMaxLength(500);
                entity.Property(e => e.Category).HasMaxLength(100);
                entity.HasOne(e => e.Author)
                    .WithMany()
                    .HasForeignKey(e => e.AuthorId)
                    .OnDelete(DeleteBehavior.SetNull);
                entity.HasOne(e => e.Work)
                    .WithMany()
                    .HasForeignKey(e => e.WorkId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ==================== FAVORITE ====================
            modelBuilder.Entity<Favorite>(entity =>
            {
                entity.HasKey(e => e.FavoriteId);
                entity.Property(e => e.AddedDate).HasDefaultValueSql("GETDATE()");
                entity.HasOne(e => e.User)
                    .WithMany(u => u.Favorites)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Work)
                    .WithMany(w => w.Favorites)
                    .HasForeignKey(e => e.WorkId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ==================== COMMENT ====================
            modelBuilder.Entity<Comment>(entity =>
            {
                entity.HasKey(e => e.CommentId);
                entity.Property(e => e.CommentText).IsRequired();
                entity.Property(e => e.Date).HasDefaultValueSql("GETDATE()");
                entity.HasOne(e => e.User)
                    .WithMany(u => u.Comments)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Work)
                    .WithMany(w => w.Comments)
                    .HasForeignKey(e => e.WorkId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ==================== QUIZ RESULT ====================
            modelBuilder.Entity<QuizResult>(entity =>
            {
                entity.HasKey(e => e.ResultId);
                entity.Property(e => e.QuizType).IsRequired().HasMaxLength(50);
                entity.Property(e => e.CompletedDate).HasDefaultValueSql("GETDATE()");
                entity.HasOne(e => e.User)
                    .WithMany(u => u.QuizResults)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ==================== USER STATISTICS ====================
            modelBuilder.Entity<UserStatistics>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.TotalQuizzes).HasDefaultValue(0);
                entity.Property(e => e.TotalCorrect).HasDefaultValue(0);
                entity.Property(e => e.TotalWrong).HasDefaultValue(0);
                entity.Property(e => e.TotalScore).HasDefaultValue(0);
                entity.Property(e => e.CurrentStreak).HasDefaultValue(0);
                entity.Property(e => e.BestStreak).HasDefaultValue(0);
                entity.HasOne(e => e.User)
                    .WithOne(u => u.Statistics)
                    .HasForeignKey<UserStatistics>(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ==================== MEMBER WORK VOTE ====================
         /*   modelBuilder.Entity<MemberWorkVote>(entity =>
            {
                entity.HasKey(e => e.VoteId);
                entity.Property(e => e.VotedDate).HasDefaultValueSql("GETDATE()");
                entity.HasOne(e => e.User)
                    .WithMany(u => u.MemberWorkVotes)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Work)
                    .WithMany(w => w.MemberWorkVotes)
                    .HasForeignKey(e => e.WorkId)
                    .OnDelete(DeleteBehavior.Cascade);
            });*/
        }
    }
}