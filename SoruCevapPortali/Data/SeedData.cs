using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Helpers;
using SoruCevapPortali.Models;

namespace SoruCevapPortali.Data
{
    // Uygulama ilk çalıştığında veritabanına başlangıç verilerini ekler:
    // admin kullanıcısı, örnek üye, kategoriler ve örnek sorular. Veri varsa tekrar eklemez.
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<AppDbContext>();

            // Projede hiç migration yoksa tablolar oluşturulamaz; anlaşılır bir hata verelim.
            if (!context.Database.GetMigrations().Any())
            {
                throw new InvalidOperationException(
                    "Migration bulunamadı! Package Manager Console'da önce 'Add-Migration Ilk' ve ardından 'Update-Database' komutlarını çalıştırın.");
            }

            // Bekleyen migration varsa veritabanına uygular (Update-Database ile aynı işi yapar)
            await context.Database.MigrateAsync();

            if (await context.Users.AnyAsync())
                return;

            // ---- Kullanıcılar ----
            var admin = new User
            {
                UserName = "admin",
                FullName = "Site Yöneticisi",
                Email = "admin@sorucevap.com",
                PasswordHash = PasswordHelper.HashPassword("Admin123"),
                Role = "Admin"
            };
            var uye = new User
            {
                UserName = "ahmet",
                FullName = "Ahmet Yılmaz",
                Email = "ahmet@sorucevap.com",
                PasswordHash = PasswordHelper.HashPassword("Uye123"),
                Role = "Uye"
            };
            context.Users.AddRange(admin, uye);

            // ---- Kategoriler ----
            var web = new Category { Name = "Web Geliştirme", Description = "HTML, CSS, JavaScript, ASP.NET Core", Icon = "globe" };
            var db = new Category { Name = "Veritabanı", Description = "SQL Server, MySQL, Entity Framework", Icon = "database" };
            var prog = new Category { Name = "Programlama", Description = "C#, Java, Python ve diğer diller", Icon = "code-slash" };
            context.Categories.AddRange(
                prog, web, db,
                new Category { Name = "Mobil", Description = "Android, iOS, Flutter", Icon = "phone" },
                new Category { Name = "Ağ ve Güvenlik", Description = "Ağ yapıları, siber güvenlik", Icon = "shield-lock" },
                new Category { Name = "Genel", Description = "Diğer tüm konular", Icon = "chat-dots" }
            );
            await context.SaveChangesAsync();

            // ---- Örnek soru ve cevaplar ----
            var tagMvc = new Tag { Name = "asp.net-core" };
            var tagEf = new Tag { Name = "entity-framework" };
            var tagCs = new Tag { Name = "csharp" };
            var tagSql = new Tag { Name = "sql-server" };

            var q1 = new Question
            {
                Title = "ASP.NET Core MVC'de Repository deseni neden kullanılır?",
                Content = "Controller içinde doğrudan DbContext kullanmak yerine neden Repository sınıfları oluşturuyoruz? Avantajları nelerdir?",
                CategoryId = web.Id, UserId = uye.Id, ViewCount = 42,
                Tags = new List<Tag> { tagMvc, tagEf },
                Created = DateTime.Now.AddDays(-3)
            };
            var q2 = new Question
            {
                Title = "Entity Framework Core'da Migration nasıl oluşturulur?",
                Content = "Code-First yaklaşımında model sınıflarımı yazdım. Veritabanını oluşturmak için hangi komutları çalıştırmam gerekiyor?",
                CategoryId = db.Id, UserId = uye.Id, ViewCount = 18,
                Tags = new List<Tag> { tagEf, tagSql },
                Created = DateTime.Now.AddDays(-1)
            };
            var q3 = new Question
            {
                Title = "C# dilinde async ve await ne işe yarar?",
                Content = "Repository metotlarında async Task ve await kullanılıyor. Bunları kullanmazsak ne olur, farkı nedir?",
                CategoryId = prog.Id, UserId = admin.Id, ViewCount = 7,
                Tags = new List<Tag> { tagCs },
                Created = DateTime.Now.AddHours(-5)
            };
            foreach (var q in new[] { q1, q2, q3 })
                q.Updated = q.Created;
            context.Questions.AddRange(q1, q2, q3);
            await context.SaveChangesAsync();

            context.Answers.AddRange(
                new Answer
                {
                    QuestionId = q1.Id, UserId = admin.Id, IsAccepted = true,
                    Content = "Repository deseni veri erişim kodunu tek bir katmanda toplar. Böylece controller'lar sadece iş akışıyla ilgilenir, aynı sorgu kodu tekrar yazılmaz ve ileride veritabanı değişirse sadece repository değişir.",
                    Created = DateTime.Now.AddDays(-2)
                },
                new Answer
                {
                    QuestionId = q2.Id, UserId = admin.Id,
                    Content = "Package Manager Console'da önce Add-Migration IlkMigration, ardından Update-Database komutunu çalıştırmanız yeterli. appsettings.json içindeki bağlantı cümlesini kontrol etmeyi unutmayın.",
                    Created = DateTime.Now.AddHours(-20)
                }
            );
            await context.SaveChangesAsync();
        }
    }
}
