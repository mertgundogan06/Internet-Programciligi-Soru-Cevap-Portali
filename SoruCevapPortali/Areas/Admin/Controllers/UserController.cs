using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortali.Helpers;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;
using System.Security.Claims;

namespace SoruCevapPortali.Areas.Admin.Controllers
{
    // Kullanıcı yönetimi: listeleme, ekleme, düzenleme, silme, aktif/pasif
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserRepository _userRepository;

        public UserController(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        public async Task<IActionResult> Index()
        {
            var users = await _userRepository.GetListWithCountsAsync();
            return View(users);
        }

        public IActionResult Add()
        {
            return View(new UserAddModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(UserAddModel model)
        {
            if (await _userRepository.UserNameExistsAsync(model.UserName))
                ModelState.AddModelError("UserName", "Bu kullanıcı adı zaten kullanılıyor!");
            if (await _userRepository.EmailExistsAsync(model.Email))
                ModelState.AddModelError("Email", "Bu e-posta zaten kayıtlı!");

            if (!ModelState.IsValid)
                return View(model);

            var user = new User
            {
                UserName = model.UserName.Trim(),
                FullName = model.FullName.Trim(),
                Email = model.Email.Trim(),
                Role = model.Role,
                IsActive = model.IsActive,
                PasswordHash = PasswordHelper.HashPassword(model.Password)   // şifre hash'lenerek saklanır
            };
            await _userRepository.AddAsync(user);
            TempData["Message"] = "Kullanıcı eklendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return NotFound();

            var model = new UserUpdateModel
            {
                Id = user.Id,
                UserName = user.UserName,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                IsActive = user.IsActive
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UserUpdateModel model)
        {
            if (await _userRepository.UserNameExistsAsync(model.UserName, model.Id))
                ModelState.AddModelError("UserName", "Bu kullanıcı adı zaten kullanılıyor!");
            if (await _userRepository.EmailExistsAsync(model.Email, model.Id))
                ModelState.AddModelError("Email", "Bu e-posta zaten kayıtlı!");
            if (model.Id == CurrentUserId && (model.Role != "Admin" || !model.IsActive))
                ModelState.AddModelError("", "Kendi yetkinizi düşüremez veya kendinizi pasif yapamazsınız!");

            if (!ModelState.IsValid)
                return View(model);

            var user = await _userRepository.GetByIdAsync(model.Id);
            if (user == null)
                return NotFound();

            user.UserName = model.UserName.Trim();
            user.FullName = model.FullName.Trim();
            user.Email = model.Email.Trim();
            user.Role = model.Role;
            user.IsActive = model.IsActive;
            if (!string.IsNullOrEmpty(model.NewPassword))
                user.PasswordHash = PasswordHelper.HashPassword(model.NewPassword);

            await _userRepository.UpdateAsync(user);
            TempData["Message"] = "Kullanıcı güncellendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return NotFound();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(User model)
        {
            if (model.Id == CurrentUserId)
            {
                TempData["Error"] = "Kendi hesabınızı silemezsiniz!";
                return RedirectToAction("Index");
            }
            await _userRepository.DeleteWithContentAsync(model.Id);
            TempData["Message"] = "Kullanıcı ve tüm içerikleri silindi.";
            return RedirectToAction("Index");
        }

        // AJAX: kullanıcıyı aktif / pasif yap (pasif kullanıcı giriş yapamaz)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            if (id == CurrentUserId)
                return Json(new ResultModel { Status = false, Message = "Kendinizi pasif yapamazsınız!" });

            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return Json(new ResultModel { Status = false, Message = "Kullanıcı bulunamadı." });

            user.IsActive = !user.IsActive;
            await _userRepository.UpdateAsync(user);
            return Json(new ResultModel { Status = true, Message = user.IsActive ? "Kullanıcı aktif edildi." : "Kullanıcı pasif yapıldı.", Data = user.IsActive });
        }
    }
}
