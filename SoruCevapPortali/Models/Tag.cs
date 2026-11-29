namespace SoruCevapPortali.Models
{
    // Soru ile Etiket arasında çoka-çok (many-to-many) ilişki vardır.
    // EF Core ara tabloyu (QuestionTag) kendisi oluşturur.
    public class Tag : BaseEntity
    {
        public string Name { get; set; }

        public ICollection<Question> Questions { get; set; }
    }
}
