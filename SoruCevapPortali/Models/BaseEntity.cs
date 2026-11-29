namespace SoruCevapPortali.Models
{
    // Tüm tablolarda ortak olan alanlar tek bir yerde tutulur.
    // GenericRepository<T> sadece BaseEntity'den türeyen sınıflarla çalışır.
    public class BaseEntity
    {
        public int Id { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime Created { get; set; } = DateTime.Now;
        public DateTime Updated { get; set; } = DateTime.Now;
    }
}
