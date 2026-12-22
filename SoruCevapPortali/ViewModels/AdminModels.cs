using SoruCevapPortali.Models;
using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.ViewModels
{
    public class DashboardViewModel
    {
        public int QuestionCount { get; set; }
        public int AnswerCount { get; set; }
        public int UserCount { get; set; }
        public int CategoryCount { get; set; }
        public int TagCount { get; set; }
        public int UnansweredCount { get; set; }
        public List<Question> LatestQuestions { get; set; } = new List<Question>();
        public List<Answer> LatestAnswers { get; set; } = new List<Answer>();
    }

    public class UserModel
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public DateTime Created { get; set; }
        public bool IsLocked { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
    }

    public class UserRoleModel
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public List<RoleCheckModel> Roles { get; set; } = new List<RoleCheckModel>();
    }

    public class RoleCheckModel
    {
        public string RoleName { get; set; }
        public bool IsSelected { get; set; }
    }

    public class RoleModel
    {
        public string Id { get; set; }

        [Display(Name = "Rol Adı")]
        [Required(ErrorMessage = "Rol adı giriniz!")]
        [StringLength(30, ErrorMessage = "Rol adı en fazla 30 karakter olmalıdır!")]
        public string Name { get; set; }

        public int UserCount { get; set; }
    }
}
