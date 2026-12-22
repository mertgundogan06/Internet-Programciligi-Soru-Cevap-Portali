namespace SoruCevapPortali.Models
{
    public class Tag : BaseEntity
    {
        public string Name { get; set; }

        public ICollection<Question> Questions { get; set; }
    }
}
