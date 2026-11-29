namespace SoruCevapPortali.Models
{
    // Kullanıcı tablosu. Şifre açık metin olarak değil, hash'lenmiş olarak saklanır (PasswordHash).
    // Role: "Admin" veya "Uye". Cookie'ye rol bilgisi olarak yazılır, [Authorize(Roles = "Admin")] bunu kontrol eder.
    // IsActive (BaseEntity'den): false ise kullanıcı giriş yapamaz.
    public class User : BaseEntity
    {
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; } = "Uye";

        public ICollection<Question> Questions { get; set; }
        public ICollection<Answer> Answers { get; set; }
    }
}
