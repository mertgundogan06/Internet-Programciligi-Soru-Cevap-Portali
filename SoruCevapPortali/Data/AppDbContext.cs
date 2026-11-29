using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Models;

namespace SoruCevapPortali.Data
{
    // Code-First: veritabanı tabloları bu sınıftaki DbSet'lerden oluşturulur.
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<Tag> Tags { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ---- Zorunlu alanlar, uzunluklar, benzersiz alanlar ----
            builder.Entity<User>().Property(x => x.UserName).IsRequired().HasMaxLength(30);
            builder.Entity<User>().Property(x => x.FullName).IsRequired().HasMaxLength(100);
            builder.Entity<User>().Property(x => x.Email).IsRequired().HasMaxLength(100);
            builder.Entity<User>().Property(x => x.PasswordHash).IsRequired();
            builder.Entity<User>().Property(x => x.Role).IsRequired().HasMaxLength(20);
            builder.Entity<User>().HasIndex(x => x.UserName).IsUnique();
            builder.Entity<User>().HasIndex(x => x.Email).IsUnique();

            builder.Entity<Category>().Property(x => x.Name).IsRequired().HasMaxLength(50);
            builder.Entity<Category>().Property(x => x.Description).HasMaxLength(250);
            builder.Entity<Category>().Property(x => x.Icon).HasMaxLength(50);

            builder.Entity<Question>().Property(x => x.Title).IsRequired().HasMaxLength(150);
            builder.Entity<Question>().Property(x => x.Content).IsRequired();

            builder.Entity<Answer>().Property(x => x.Content).IsRequired();

            builder.Entity<Tag>().Property(x => x.Name).IsRequired().HasMaxLength(30);
            builder.Entity<Tag>().HasIndex(x => x.Name).IsUnique();

            // ---- İlişkiler ----
            // SQL Server, aynı tabloya birden fazla "cascade delete" yolu olmasına izin vermez
            // (Kullanıcı -> Soru -> Cevap ve Kullanıcı -> Cevap). Bu yüzden kullanıcıya bağlı
            // ilişkilerde Restrict kullanıyoruz; kullanıcı silinirken içeriğini repository siliyor.
            builder.Entity<Question>()
                .HasOne(x => x.User).WithMany(x => x.Questions)
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);

            // İçinde soru olan kategori silinemez
            builder.Entity<Question>()
                .HasOne(x => x.Category).WithMany(x => x.Questions)
                .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);

            // Soru silinince cevapları da silinir
            builder.Entity<Answer>()
                .HasOne(x => x.Question).WithMany(x => x.Answers)
                .HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Answer>()
                .HasOne(x => x.User).WithMany(x => x.Answers)
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);

            // Soru <-> Etiket çoka-çok ilişki, ara tablo: QuestionTag
            builder.Entity<Question>()
                .HasMany(x => x.Tags).WithMany(x => x.Questions)
                .UsingEntity(j => j.ToTable("QuestionTag"));
        }
    }
}
