using Microsoft.AspNetCore.Identity;

namespace SoruCevapPortali.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }
        public string About { get; set; }
        public DateTime Created { get; set; } = DateTime.Now;

        public ICollection<Question> Questions { get; set; }
        public ICollection<Answer> Answers { get; set; }
    }
}
