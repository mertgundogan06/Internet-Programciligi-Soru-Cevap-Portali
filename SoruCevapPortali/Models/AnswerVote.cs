namespace SoruCevapPortali.Models
{
    public class AnswerVote : BaseEntity
    {
        public int Value { get; set; }

        public int AnswerId { get; set; }
        public Answer Answer { get; set; }

        public string UserId { get; set; }
        public AppUser User { get; set; }
    }
}
