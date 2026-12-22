using Microsoft.AspNetCore.Mvc.Rendering;
using SoruCevapPortali.Models;
using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.ViewModels
{
    public class QuestionModel
    {
        public int Id { get; set; }

        [Display(Name = "Başlık")]
        [Required(ErrorMessage = "Soru başlığı giriniz!")]
        [StringLength(150, MinimumLength = 10, ErrorMessage = "Başlık 10-150 karakter olmalıdır!")]
        public string Title { get; set; }

        [Display(Name = "Soru Detayı")]
        [Required(ErrorMessage = "Sorunuzu detaylı yazınız!")]
        [MinLength(20, ErrorMessage = "Soru detayı en az 20 karakter olmalıdır!")]
        public string Content { get; set; }

        [Display(Name = "Kategori")]
        [Required(ErrorMessage = "Kategori seçiniz!")]
        public int? CategoryId { get; set; }

        [Display(Name = "Etiketler")]
        [StringLength(200)]
        public string Tags { get; set; }

        public List<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
    }

    public class AnswerModel
    {
        public int QuestionId { get; set; }

        [Display(Name = "Cevabınız")]
        [Required(ErrorMessage = "Cevap yazınız!")]
        [MinLength(10, ErrorMessage = "Cevap en az 10 karakter olmalıdır!")]
        public string Content { get; set; }
    }

    public class QuestionListViewModel
    {
        public List<Question> Questions { get; set; } = new List<Question>();
        public List<Category> Categories { get; set; } = new List<Category>();
        public List<Tag> PopularTags { get; set; } = new List<Tag>();
        public List<TopUserModel> TopUsers { get; set; } = new List<TopUserModel>();

        public string Q { get; set; }
        public int? CategoryId { get; set; }
        public string Tag { get; set; }
        public string Sort { get; set; }

        public int Page { get; set; } = 1;
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }

        public string Title { get; set; } = "Tüm Sorular";
    }

    public class QuestionDetailViewModel
    {
        public Question Question { get; set; }
        public List<Answer> Answers { get; set; } = new List<Answer>();
        public AnswerModel NewAnswer { get; set; } = new AnswerModel();

        public int QuestionScore { get; set; }
        public int MyQuestionVote { get; set; }
        public Dictionary<int, int> MyAnswerVotes { get; set; } = new Dictionary<int, int>();
        public bool IsOwner { get; set; }
        public string CurrentUserId { get; set; }
    }

    public class TopUserModel
    {
        public string UserName { get; set; }
        public string FullName { get; set; }
        public int AnswerCount { get; set; }
    }

    public class ProfileViewModel
    {
        public AppUser User { get; set; }
        public int Point { get; set; }
        public int QuestionCount { get; set; }
        public int AnswerCount { get; set; }
        public List<Question> Questions { get; set; } = new List<Question>();
        public List<Answer> Answers { get; set; } = new List<Answer>();
        public bool IsMe { get; set; }
    }

    public class ResultModel
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
    }
}
