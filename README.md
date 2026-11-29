# SoruCevap Portalı — Ara Sınav (Vize) Sürümü

İnternet Programcılığı I dersi proje ödevi — **Soru-Cevap Portalı** (öğrenci no son rakamı: 1).
Bu sürüm sadece ara sınav iş paketlerini içerir.

| İş paketi | Nerede |
|---|---|
| Veritabanı tasarımı | `Models/`, `Data/AppDbContext.cs` |
| Model ve ViewModeller | `Models/`, `ViewModels/` |
| Veritabanı bağlantısı ve Migration | `appsettings.json`, `Program.cs`, `Add-Migration` / `Update-Database` |
| Repository yapısı | `Repositories/` (GenericRepository + tabloya özel repository'ler) |
| Yönetici paneli tasarımı | `Areas/Admin/Views/Shared/_AdminLayout.cshtml`, `wwwroot/css/admin.css` |
| Cookie bazlı oturum ve yetkilendirme | `Program.cs` (AddAuthentication().AddCookie), `Controllers/AccountController.cs`, `[Authorize(Roles = "Admin")]` |
| Yönetici sayfaları | `Areas/Admin/Controllers/` (Kategori, Soru, Cevap, Etiket, Kullanıcı) |
| AJAX | `wwwroot/js/admin.js` (aktif/pasif, silme, en iyi cevap) |

## Kurulum

1. `SoruCevapPortali.sln` dosyasını Visual Studio 2022 ile açın.
2. `appsettings.json` içindeki bağlantı cümlesini kontrol edin (varsayılan: LocalDB, SQL Server Express için `Server=.\SQLEXPRESS`).
3. Package Manager Console:
   ```
   Add-Migration Ilk
   Update-Database
   ```
4. F5 ile çalıştırın. İlk çalıştırmada kullanıcılar, kategoriler ve örnek sorular eklenir.

| Yetki | Kullanıcı adı | Şifre |
|---|---|---|
| Admin | `admin` | `Admin123` |
| Üye | `ahmet` | `Uye123` (yönetim paneline giremez) |

Yönetim paneli: `/Admin`
