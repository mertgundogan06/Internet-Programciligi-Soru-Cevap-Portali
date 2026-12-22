<div align="center">

# 💬 İnternet Programcılığı I – Soru-Cevap Portalı

### ASP.NET Core MVC Final Projesi

Kullanıcıların soru sorup cevap verebildiği, oylama ve "en iyi cevap" sistemine sahip,<br/>
yönetim paneli ile yönetilen bir **soru-cevap platformu**.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-5C2D91?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-12-239120?style=for-the-badge&logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-LocalDB-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)

![Entity Framework Core](https://img.shields.io/badge/EF_Core-8.0-6DB33F?style=flat-square)
![Identity](https://img.shields.io/badge/ASP.NET_Core-Identity-0078D4?style=flat-square)
![AutoMapper](https://img.shields.io/badge/AutoMapper-14.0-BE2E2E?style=flat-square)
![SignalR](https://img.shields.io/badge/SignalR-Gerçek_Zamanlı-F7931E?style=flat-square)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.1-7952B3?style=flat-square&logo=bootstrap&logoColor=white)
![jQuery](https://img.shields.io/badge/jQuery-AJAX-0769AD?style=flat-square&logo=jquery&logoColor=white)

<img src="docs/images/01-ana-sayfa.png" alt="SoruCevap ana sayfa" width="900"/>

</div>

---

## 📑 İçindekiler

1. [Proje Hakkında](#-proje-hakkında)
2. [Özellikler](#-özellikler)
3. [Ekran Görüntüleri](#-ekran-görüntüleri)
4. [Kullanılan Teknolojiler](#️-kullanılan-teknolojiler)
5. [Mimari ve Klasör Yapısı](#️-mimari-ve-klasör-yapısı)
6. [Veritabanı Tasarımı](#️-veritabanı-tasarımı)
7. [Teknik Detaylar](#-teknik-detaylar)
8. [İş Paketleri](#-i̇ş-paketleri)
9. [Kurulum](#-kurulum)
10. [Tanıtım Videosu](#-tanıtım-videosu)
11. [Geliştirici](#-geliştirici)

---

## 📌 Proje Hakkında

Bu proje, **İnternet Programcılığı I** dersi kapsamında, öğrenci numarasının son rakamına göre belirlenen
**Soru-Cevap Portalı** konusunda geliştirilmiştir. Proje, Visual Studio 2022 üzerinde **ASP.NET Core MVC (.NET 8)**
altyapısıyla, **SQL Server** veritabanı, **Code-First** yaklaşımı ve **Repository** deseni kullanılarak hazırlanmıştır.

Sistemde iki ayrı arayüz bulunur:

| Arayüz | Kimler kullanır | Amaç |
| --- | --- | --- |
| 🌐 **Genel arayüz** | Ziyaretçiler ve üyeler | Soru sorma, cevap verme, oylama, arama, profil |
| 🛠️ **Yönetim paneli** (`/Admin`) | Sadece `Admin` rolü | İçerik moderasyonu, kategori, kullanıcı ve rol yönetimi |

### 🔎 Piyasa Araştırması

Proje hazırlanmadan önce **Stack Overflow**, **Quora** ve Türkçe soru-cevap siteleri incelenmiş,
bu platformlarda ortak olan özellikler projeye eklenmiştir:

| Piyasadaki özellik | Projedeki karşılığı |
| --- | --- |
| Kategori ve etiketlerle sınıflandırma | Kategoriler (admin yönetir) + serbest etiketler (en fazla 5) |
| Soru ve cevaplara oy verme | Her kullanıcı bir kez oy verir, tekrar basınca oy geri alınır, kendi içeriğine oy veremez |
| Kabul edilen cevap | Soru sahibi "En İyi Cevap" seçer, cevap en üste taşınır |
| İtibar puanı | Soruya + oy: 5, cevaba + oy: 10, en iyi cevap: 15, − oy: −2 |
| Arama ve sekmeler | Arama kutusu; En Yeni, Popüler, Cevapsız, Çözülmüş; sayfalama |
| Moderasyon | Admin soru/cevabı yayından kaldırır, kullanıcıyı engeller |
| Kullanıcı profili | Puan, soru ve cevap sayısı, soruları ve cevapları |

---

## ✨ Özellikler

<table>
<tr>
<td valign="top" width="50%">

### 🌐 Genel Arayüz
- Soru listesi: **arama**, kategori ve etiket filtresi, **sıralama**, sayfalama
- Soru sorma, düzenleme ve silme (sadece soru sahibi)
- Cevap yazma, kendi cevabını silme *(AJAX)*
- Soru ve cevaplara **oy verme** *(AJAX)*
- Soru sahibinin **en iyi cevabı** seçmesi *(AJAX)*
- Etiket sayfası ve görüntülenme sayacı
- Üyelik: kayıt, giriş, çıkış, profil, şifre değiştirme
- Kullanıcı profili ve **itibar puanı**
- Yöneticiden gelen **anlık duyurular** *(SignalR)*
- Mobil uyumlu tasarım

</td>
<td valign="top" width="50%">

### 🛠️ Yönetim Paneli
- **Gösterge paneli**: istatistikler, son sorular ve cevaplar
- **Canlı akış**: yeni soru/cevap bildirimi *(SignalR)*
- **Çevrimiçi kullanıcı sayısı** *(SignalR)*
- Tüm kullanıcılara **anlık duyuru** *(SignalR)*
- Kategori yönetimi: ekle, düzenle, sil, aktif/pasif *(AJAX)*
- Soru yönetimi: filtreleme, yayından kaldırma *(AJAX)*, silme
- Cevap ve etiket yönetimi *(AJAX)*
- Kullanıcı yönetimi: rol atama, engelleme *(AJAX)*, silme
- **Rol yönetimi**: rol ekleme ve silme

</td>
</tr>
</table>

---

## 📸 Ekran Görüntüleri

### Genel Arayüz

| Soru Detayı (oylama, en iyi cevap) | Soru Sorma |
| :---: | :---: |
| <img src="docs/images/02-soru-detay.png" width="440"/> | <img src="docs/images/03-soru-sor.png" width="440"/> |
| **Kullanıcı Profili ve İtibar Puanı** | **Giriş Sayfası** |
| <img src="docs/images/04-profil.png" width="440"/> | <img src="docs/images/05-giris.png" width="440"/> |

### Yönetim Paneli

| Gösterge Paneli ve SignalR Canlı Akış | Kategori Yönetimi |
| :---: | :---: |
| <img src="docs/images/06-admin-panel.png" width="440"/> | <img src="docs/images/07-admin-kategoriler.png" width="440"/> |
| **Soru Yönetimi** | **Kullanıcı ve Rol Yönetimi** |
| <img src="docs/images/08-admin-sorular.png" width="440"/> | <img src="docs/images/09-admin-kullanicilar.png" width="440"/> |

<details>
<summary>📱 Mobil görünüm</summary>
<br/>
<img src="docs/images/10-mobil.png" width="300"/>
</details>

---

## 🛠️ Kullanılan Teknolojiler

| Katman | Teknoloji | Kullanım amacı |
| --- | --- | --- |
| Çatı | ASP.NET Core MVC (.NET 8) | Model-View-Controller mimarisi |
| Veritabanı | SQL Server (LocalDB) | Verilerin saklanması |
| ORM | Entity Framework Core 8 | Code-First, Migration, LINQ sorguları |
| Veri erişimi | Repository deseni | `GenericRepository<T>` + tabloya özel repository'ler |
| Mapping | AutoMapper 14 | ViewModel ↔ Entity dönüşümleri (`MapProfile`) |
| Üyelik | ASP.NET Core Identity | Kayıt, giriş, şifre hash'leme, roller, cookie oturumu |
| Gerçek zamanlı | SignalR | Admin bildirimleri, çevrimiçi sayısı, duyurular |
| İstemci | jQuery AJAX | Sayfa yenilenmeden oy, durum değiştirme, silme |
| Arayüz | Bootstrap 5, Bootstrap Icons | Duyarlı (responsive) tasarım |
| Mimari bölme | Areas | Yönetim panelinin genel siteden ayrılması |

---

## 🏗️ Mimari ve Klasör Yapısı

```mermaid
flowchart LR
    U([Tarayıcı]) -->|HTTP isteği| C[Controller]
    U <-->|AJAX / JSON| C
    C -->|ViewModel ↔ Entity| M[AutoMapper<br/>MapProfile]
    C --> R[Repository]
    R --> DB[(AppDbContext<br/>EF Core)]
    DB --> SQL[(SQL Server)]
    C -->|Model| V[Razor View]
    V -->|HTML| U
    C -->|IHubContext| H{{SignalR Hub}}
    H <-->|WebSocket| U
```

```text
SoruCevapPortali/
├── Areas/Admin/          Yönetim paneli (Controller, View, _AdminLayout)
├── Controllers/          Genel arayüz controller'ları
├── Data/                 AppDbContext (Code-First) ve SeedData
├── Helpers/              Türkçe Identity mesajları, tarih yardımcıları
├── Hubs/                 SignalR Hub (GenelHub)
├── Mapping/              AutoMapper profili (MapProfile)
├── Models/               Entity sınıfları (veritabanı tabloları)
├── Repositories/         GenericRepository ve tabloya özel repository'ler
├── ViewModels/           Form ve sayfa modelleri
├── Views/                Genel arayüz view'ları
└── wwwroot/              CSS, JavaScript (AJAX + SignalR), kütüphaneler
```

---

## 🗄️ Veritabanı Tasarımı

```mermaid
erDiagram
    AppUser ||--o{ Question : "sorar"
    AppUser ||--o{ Answer : "cevaplar"
    AppUser }o--o{ IdentityRole : "rolü"
    Category ||--o{ Question : "içerir"
    Question ||--o{ Answer : "cevapları"
    Question }o--o{ Tag : "etiketleri"
    Question ||--o{ QuestionVote : "oyları"
    Answer ||--o{ AnswerVote : "oyları"
    AppUser ||--o{ QuestionVote : "verir"
    AppUser ||--o{ AnswerVote : "verir"

    AppUser {
        string Id PK
        string UserName
        string Email
        string FullName
        string About
    }
    Category {
        int Id PK
        string Name
        string Description
        string Icon
        bool IsActive
    }
    Question {
        int Id PK
        string Title
        string Content
        int ViewCount
        int CategoryId FK
        string UserId FK
        bool IsActive
    }
    Answer {
        int Id PK
        string Content
        bool IsAccepted
        int QuestionId FK
        string UserId FK
    }
    Tag {
        int Id PK
        string Name
    }
    QuestionVote {
        int Id PK
        int Value
        int QuestionId FK
        string UserId FK
    }
    AnswerVote {
        int Id PK
        int Value
        int AnswerId FK
        string UserId FK
    }
```

- Tüm tablolar ortak alanları (`Id`, `IsActive`, `Created`, `Updated`) `BaseEntity` sınıfından alır.
- Soru ile etiket arasında **çoka-çok** ilişki vardır; ara tablo `QuestionTag` EF Core tarafından oluşturulur.
- Soru silinince cevapları ve oyları da silinir (**Cascade**). Kullanıcıya bağlı ilişkiler **Restrict** olarak
  tanımlanmıştır, çünkü SQL Server aynı tabloya birden fazla cascade yoluna izin vermez.
- İçinde soru bulunan kategori silinemez, pasif yapılır.
- Bir kullanıcı bir soruya ya da cevaba yalnızca bir kez oy verebilir (benzersiz index).

---

## 🔧 Teknik Detaylar

### Repository Deseni
Controller'lar veritabanına doğrudan erişmez. Ortak CRUD işlemleri `GenericRepository<T>` içinde bir kez yazılmıştır
(`GetAllAsync`, `GetByIdAsync`, `Where`, `AddAsync`, `UpdateAsync`, `DeleteAsync`, `CountAsync`). Tabloya özel
sorgular ilgili repository'de bulunur. Repository'ler `Program.cs` içinde `AddScoped` ile kaydedilir ve
controller'lara constructor üzerinden enjekte edilir.

### Mapping (AutoMapper)
ViewModel ile Entity arasındaki tüm dönüşümler `Mapping/MapProfile.cs` içinde tanımlıdır.
Yeni kayıtta `_mapper.Map<Category>(model)`, güncellemede `_mapper.Map(model, category)` kullanılır.
Formdan gelmemesi gereken alanlar `Ignore()` ile korunur, hesaplanan alanlar `MapFrom()` ile doldurulur.

| Kaynak ↔ Hedef | Kullanıldığı yer |
| --- | --- |
| `Category` ↔ `CategoryModel` | Kategori listesi (soru sayısıyla), ekleme, düzenleme, silme |
| `Question` ↔ `QuestionModel` | Soru sorma ve düzenleme (etiketler metin ↔ liste) |
| `AnswerModel` → `Answer` | Cevap ekleme |
| `RegisterModel` → `AppUser` | Üye kaydı |
| `AppUser` ↔ `ProfileEditModel` | Profil düzenleme |
| `AppUser` → `UserModel` | Admin kullanıcı listesi (engelli mi?) |
| `IdentityRole` ↔ `RoleModel` | Rol listesi, ekleme, silme |

### Üyelik, Oturum ve Yetkilendirme
- **ASP.NET Core Identity** ile kayıt ve giriş yapılır; şifreler hash'lenerek saklanır.
- Oturum, şifreli ve `HttpOnly` bir **cookie** (`SoruCevap.Auth`) ile tutulur.
- `[Authorize]` giriş ister, `[Authorize(Roles = "Admin")]` yönetim paneline sadece adminleri alır.
- Roller: `Admin`, `Uye` (sistem rolleri) + panelden eklenebilen yeni roller.
- 5 hatalı girişte hesap 5 dakika kilitlenir; admin bir kullanıcıyı süresiz engelleyebilir.
- Identity hata mesajları Türkçeleştirilmiştir. Tüm formlarda CSRF koruması (`ValidateAntiForgeryToken`) vardır.

### AJAX Kullanılan Yerler

| Sayfa | İşlem |
| --- | --- |
| Soru detayı | Soru ve cevaplara oy verme, en iyi cevabı seçme, kendi cevabını silme |
| Admin: Kategoriler, Sorular, Cevaplar | Aktif / Pasif değiştirme |
| Admin: Cevaplar, Etiketler | Satırı sayfadan kaldırarak silme |
| Admin: Kullanıcılar | Engelleme / engeli kaldırma |

### SignalR (Yönetim Paneli)
- Yeni soru veya cevap eklenince admin panelinde **canlı akış** ve bildirim zili anında güncellenir.
- Panelde sitedeki **çevrimiçi kullanıcı sayısı** canlı gösterilir.
- Admin, sitedeki herkese **anlık duyuru** gönderebilir; duyuru tüm kullanıcıların ekranında bildirim olarak çıkar.

---

## ✅ İş Paketleri

| Yapılacak iş paketi | Ara Sınav | Final | Durum |
| --- | :---: | :---: | :---: |
| Veritabanının tasarımı | √ | √ | ✅ |
| Model ve ViewModellerin oluşturulması | √ | √ | ✅ |
| Veritabanı bağlantısı ve Migration işlemleri | √ | √ | ✅ |
| Repository yapısının oluşturulması | √ | √ | ✅ |
| Yönetici (Admin) panelinin tasarımı | √ | √ | ✅ |
| Cookie bazlı oturum açma ve yetkilendirme sistemi | √ | √ | ✅ |
| Yönetici sayfalarının kodlanması | √ | √ | ✅ |
| En az bir bölümde AJAX metodunun kullanılması | √ | √ | ✅ |
| Proje kodlarının GitHub platformuna yüklenmesi | √ | √ | ✅ |
| Kullanıcı arayüzünün tasarımı | | √ | ✅ |
| Kullanıcı sayfalarının kodlanması | | √ | ✅ |
| Yönetici panelinde SignalR kullanımı | | √ | ✅ |
| ASP.NET Identity üyelik sisteminin kurulumu | | √ | ✅ |
| Rol (yetki) yönetimi | | √ | ✅ |
| Proje kodlarının GitHub platformunda güncellenmesi | | √ | ✅ |
| Proje tanıtım videosunun YouTube'a yüklenmesi | | √ | ✅ |
| Mapping (AutoMapper) | | √ | ✅ |

---

## 🚀 Kurulum

**Gereksinimler:** Visual Studio 2022 (ASP.NET ve web geliştirme iş yükü), .NET 8 SDK, SQL Server LocalDB

1. Depoyu klonlayın veya ZIP olarak indirin:
   ```bash
   git clone https://github.com/mertgundogan06/Internet-Programciligi-I-Soru-Cevap-Portali.git
   ```
2. `SoruCevapPortali.sln` dosyasını Visual Studio 2022 ile açın.
3. Gerekirse `SoruCevapPortali/appsettings.json` içindeki bağlantı cümlesini düzenleyin
   (varsayılan: `Server=(localdb)\MSSQLLocalDB;Database=SoruCevapPortaliFinalDb`).
4. **Araçlar > NuGet Paket Yöneticisi > Paket Yöneticisi Konsolu** üzerinden veritabanını oluşturun
   (migration dosyaları `SoruCevapPortali/Migrations` klasöründe hazırdır):
   ```powershell
   Update-Database
   ```
5. `Ctrl + F5` ile çalıştırın. İlk çalıştırmada roller, kullanıcılar, kategoriler ve örnek sorular otomatik eklenir.

### 🔑 Demo Hesaplar

| Rol | Kullanıcı adı | Şifre |
| --- | --- | --- |
| Admin | `admin` | `Admin123` |
| Üye | `ahmet` | `Uye123` |

Yönetim paneli adresi: `/Admin`

---

## 🎬 Tanıtım Videosu

[![Tanıtım Videosu](https://img.shields.io/badge/YouTube-Tanıtım_Videosunu_İzle-FF0000?style=for-the-badge&logo=youtube&logoColor=white)](https://www.youtube.com/watch?v=https://youtu.be/OZea8n84KUI)

---

## 👤 Geliştirici

| | |
| --- | --- |
| **Ad Soyad** | Muhammed Mert Gündoğan |
| **Öğrenci No** | 20251129021 |
| **Ders** | İnternet Programcılığı I |
| **Proje Konusu** | Soru-Cevap Portalı |

<div align="center">

⭐ *Bu proje İnternet Programcılığı I dersi kapsamında eğitim amaçlı geliştirilmiştir.*

</div>
