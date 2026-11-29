using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.ViewModels
{
    // Soru ekleme / düzenleme formu
    public class QuestionModel
    {
        public int Id { get; set; }

        [Display(Name = "Başlık")]
        [Required(ErrorMessage = "Soru başlığı giriniz!")]
        [StringLength(150, MinimumLength = 10, ErrorMessage = "Başlık 10-150 karakter olmalıdır!")]
        public string Title { get; set; }

        [Display(Name = "Soru Detayı")]
        [Required(ErrorMessage = "Soru detayını giriniz!")]
        [MinLength(20, ErrorMessage = "Soru detayı en az 20 karakter olmalıdır!")]
        public string Content { get; set; }

        [Display(Name = "Kategori")]
        [Required(ErrorMessage = "Kategori seçiniz!")]
        public int? CategoryId { get; set; }

        [Display(Name = "Etiketler")]
        [StringLength(200)]
        public string Tags { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        // Kategori açılır listesi (dropdown) için
        public List<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
    }

    // Soru detayında cevap ekleme formu
    public class AnswerModel
    {
        public int QuestionId { get; set; }

        [Display(Name = "Cevap")]
        [Required(ErrorMessage = "Cevap yazınız!")]
        [MinLength(10, ErrorMessage = "Cevap en az 10 karakter olmalıdır!")]
        public string Content { get; set; }
    }

    // AJAX isteklerine dönen ortak cevap
    public class ResultModel
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
    }
}
