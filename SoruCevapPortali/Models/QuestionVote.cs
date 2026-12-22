namespace SoruCevapPortali.Models
{
    public class QuestionVote : BaseEntity
    {
        public int Value { get; set; }

        public int QuestionId { get; set; }
        public Question Question { get; set; }

        public string UserId { get; set; }
        public AppUser User { get; set; }
    }
}
