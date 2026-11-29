using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.ViewModels
{
    // Formlarda Entity yerine ViewModel kullanırız: sadece formda olması gereken alanlar
    // ve doğrulama (validation) kuralları burada bulunur.
    public class CategoryModel
    {
        public int Id { get; set; }

        [Display(Name = "Kategori Adı")]
        [Required(ErrorMessage = "Kategori adı giriniz!")]
        [StringLength(50, ErrorMessage = "Kategori adı en fazla 50 karakter olmalıdır!")]
        public string Name { get; set; }

        [Display(Name = "Açıklama")]
        [StringLength(250, ErrorMessage = "Açıklama en fazla 250 karakter olmalıdır!")]
        public string Description { get; set; }

        [Display(Name = "İkon (Bootstrap Icons adı)")]
        [StringLength(50)]
        public string Icon { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }
}
