using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Data;
using SoruCevapPortali.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// ---- Veritabanı bağlantısı (SQL Server) ----
// Bağlantı cümlesi appsettings.json içindeki "DefaultConnection" alanından okunur.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ---- Cookie bazlı oturum açma (Authentication) ----
// Kullanıcı giriş yapınca bilgileri (Id, kullanıcı adı, rol) şifreli bir cookie'ye yazılır.
// Her istekte bu cookie okunarak kullanıcının kim olduğu anlaşılır.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "SoruCevap.Auth";
        options.Cookie.HttpOnly = true;                       // JavaScript cookie'yi okuyamaz (XSS'e karşı)
        options.LoginPath = "/Account/Login";                 // Giriş yapmamış kullanıcı buraya yönlenir
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";   // Yetkisi olmayan (Admin olmayan) buraya
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
    });

// ---- Repository'ler (Dependency Injection) ----
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<CategoryRepository>();
builder.Services.AddScoped<QuestionRepository>();
builder.Services.AddScoped<AnswerRepository>();
builder.Services.AddScoped<TagRepository>();

var app = builder.Build();

// ---- Başlangıç verileri (admin kullanıcısı, örnek kategoriler ve sorular) ----
using (var scope = app.Services.CreateScope())
{
    await SeedData.InitializeAsync(scope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();   // Önce "kimsin?" (cookie okunur)
app.UseAuthorization();    // Sonra "yetkin var mı?" ([Authorize] kontrolü)

// Admin paneli Area route'u (genel route'tan ÖNCE tanımlanmalı)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
