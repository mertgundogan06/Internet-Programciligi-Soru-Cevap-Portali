using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Models;

namespace SoruCevapPortali.Data
{
    public class AppDbContext : IdentityDbContext<AppUser, IdentityRole, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<QuestionVote> QuestionVotes { get; set; }
        public DbSet<AnswerVote> AnswerVotes { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>().Property(x => x.Name).IsRequired().HasMaxLength(50);
            builder.Entity<Category>().Property(x => x.Description).HasMaxLength(250);
            builder.Entity<Category>().Property(x => x.Icon).HasMaxLength(50);

            builder.Entity<Question>().Property(x => x.Title).IsRequired().HasMaxLength(150);
            builder.Entity<Question>().Property(x => x.Content).IsRequired();

            builder.Entity<Answer>().Property(x => x.Content).IsRequired();

            builder.Entity<Tag>().Property(x => x.Name).IsRequired().HasMaxLength(30);
            builder.Entity<Tag>().HasIndex(x => x.Name).IsUnique();

            builder.Entity<AppUser>().Property(x => x.FullName).HasMaxLength(100);
            builder.Entity<AppUser>().Property(x => x.About).HasMaxLength(500);

            builder.Entity<Question>()
                .HasOne(x => x.User).WithMany(x => x.Questions)
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Question>()
                .HasOne(x => x.Category).WithMany(x => x.Questions)
                .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Answer>()
                .HasOne(x => x.Question).WithMany(x => x.Answers)
                .HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Answer>()
                .HasOne(x => x.User).WithMany(x => x.Answers)
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<QuestionVote>()
                .HasOne(x => x.Question).WithMany(x => x.Votes)
                .HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Cascade);
            builder.Entity<QuestionVote>()
                .HasOne(x => x.User).WithMany()
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<QuestionVote>().HasIndex(x => new { x.QuestionId, x.UserId }).IsUnique();

            builder.Entity<AnswerVote>()
                .HasOne(x => x.Answer).WithMany(x => x.Votes)
                .HasForeignKey(x => x.AnswerId).OnDelete(DeleteBehavior.Cascade);
            builder.Entity<AnswerVote>()
                .HasOne(x => x.User).WithMany()
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<AnswerVote>().HasIndex(x => new { x.AnswerId, x.UserId }).IsUnique();

            builder.Entity<Question>()
                .HasMany(x => x.Tags).WithMany(x => x.Questions)
                .UsingEntity(j => j.ToTable("QuestionTag"));
        }
    }
}
