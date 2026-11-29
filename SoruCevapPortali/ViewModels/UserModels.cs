using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.ViewModels
{
    // Kullanıcı ekleme formu (şifre zorunlu)
    public class UserAddModel
    {
        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı adı giriniz!")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3-30 karakter olmalıdır!")]
        [RegularExpression("^[a-zA-Z0-9._-]+$", ErrorMessage = "Kullanıcı adında Türkçe karakter ve boşluk kullanılamaz!")]
        public string UserName { get; set; }

        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad soyad giriniz!")]
        [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olmalıdır!")]
        public string FullName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-posta giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz!")]
        public string Email { get; set; }

        [Display(Name = "Şifre")]
        [Required(ErrorMessage = "Şifre giriniz!")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır!")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Yetki")]
        [Required(ErrorMessage = "Yetki seçiniz!")]
        public string Role { get; set; } = "Uye";

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }

    // Kullanıcı düzenleme formu (şifre boş bırakılırsa değişmez)
    public class UserUpdateModel
    {
        public int Id { get; set; }

        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı adı giriniz!")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3-30 karakter olmalıdır!")]
        [RegularExpression("^[a-zA-Z0-9._-]+$", ErrorMessage = "Kullanıcı adında Türkçe karakter ve boşluk kullanılamaz!")]
        public string UserName { get; set; }

        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad soyad giriniz!")]
        [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olmalıdır!")]
        public string FullName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-posta giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz!")]
        public string Email { get; set; }

        [Display(Name = "Yeni Şifre (değiştirmeyecekseniz boş bırakın)")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır!")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Display(Name = "Yetki")]
        [Required(ErrorMessage = "Yetki seçiniz!")]
        public string Role { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; }
    }

    public class DashboardViewModel
    {
        public int QuestionCount { get; set; }
        public int AnswerCount { get; set; }
        public int UserCount { get; set; }
        public int CategoryCount { get; set; }
        public int TagCount { get; set; }
        public int UnansweredCount { get; set; }
        public List<SoruCevapPortali.Models.Question> LatestQuestions { get; set; } = new();
        public List<SoruCevapPortali.Models.Answer> LatestAnswers { get; set; } = new();
    }
}
