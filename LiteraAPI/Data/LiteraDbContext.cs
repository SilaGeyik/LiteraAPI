using LiteraAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LiteraAPI.Data
{
    public class LiteraDbContext : DbContext
    {
        public LiteraDbContext(DbContextOptions<LiteraDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Work> Works { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<MemberAnswer> MemberAnswers { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<MemberWorkVote> MemberWorkVotes { get; set; }
        public DbSet<Period> Periods { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Foreign Keys
            modelBuilder.Entity<Work>()
                .HasOne(w => w.Author)
                .WithMany(a => a.Works)
                .HasForeignKey(w => w.AuthorId);

            modelBuilder.Entity<Question>()
                .HasOne(q => q.Author)
                .WithMany()
                .HasForeignKey(q => q.AuthorId);

            modelBuilder.Entity<Answer>()
                .HasOne(a => a.Question)
                .WithMany(q => q.Answers)
                .HasForeignKey(a => a.QuestionId);

            modelBuilder.Entity<MemberAnswer>()
                .HasOne(ma => ma.User)
                .WithMany(u => u.MemberAnswers)
                .HasForeignKey(ma => ma.UserId);

            modelBuilder.Entity<MemberAnswer>()
                .HasOne(ma => ma.Question)
                .WithMany()
                .HasForeignKey(ma => ma.QuestionId);

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.User)
                .WithMany(u => u.Favorites)
                .HasForeignKey(f => f.UserId);

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.Work)
                .WithMany(w => w.Favorites)
                .HasForeignKey(f => f.WorkId);

            modelBuilder.Entity<MemberWorkVote>()
                .HasOne(v => v.User)
                .WithMany(u => u.WorkVotes)
                .HasForeignKey(v => v.UserId);

            modelBuilder.Entity<MemberWorkVote>()
                .HasOne(v => v.Work)
                .WithMany(w => w.Votes)
                .HasForeignKey(v => v.WorkId);
        }
    }
}
