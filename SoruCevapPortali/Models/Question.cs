namespace SoruCevapPortali.Models
{
    public class Question : BaseEntity
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public int ViewCount { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public string UserId { get; set; }
        public AppUser User { get; set; }

        public ICollection<Answer> Answers { get; set; }
        public ICollection<Tag> Tags { get; set; }
        public ICollection<QuestionVote> Votes { get; set; }
    }
}
