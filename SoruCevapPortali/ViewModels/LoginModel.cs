using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.ViewModels
{
    public class LoginModel
    {
        [Display(Name = "Kullanıcı Adı veya E-Posta")]
        [Required(ErrorMessage = "Kullanıcı adı veya e-posta giriniz!")]
        public string UserName { get; set; }

        [Display(Name = "Şifre")]
        [Required(ErrorMessage = "Şifre giriniz!")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Beni Hatırla")]
        public bool RememberMe { get; set; }

        public string ReturnUrl { get; set; }
    }
}
