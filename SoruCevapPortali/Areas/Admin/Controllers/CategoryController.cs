using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly CategoryRepository _categoryRepository;

        public CategoryController(CategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.GetListWithQuestionsAsync();
            return View(categories);
        }

        public IActionResult Add()
        {
            return View(new CategoryModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(CategoryModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            // ViewModel -> Entity dönüşümü
            var category = new Category
            {
                Name = model.Name,
                Description = model.Description,
                Icon = model.Icon,
                IsActive = model.IsActive
            };
            await _categoryRepository.AddAsync(category);
            TempData["Message"] = "Kategori eklendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return NotFound();

            // Entity -> ViewModel dönüşümü
            var model = new CategoryModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                Icon = category.Icon,
                IsActive = category.IsActive
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(CategoryModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var category = await _categoryRepository.GetByIdAsync(model.Id);
            if (category == null)
                return NotFound();

            category.Name = model.Name;
            category.Description = model.Description;
            category.Icon = model.Icon;
            category.IsActive = model.IsActive;
            await _categoryRepository.UpdateAsync(category);
            TempData["Message"] = "Kategori güncellendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return NotFound();
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Category model)
        {
            // İçinde soru bulunan kategori silinemez (veritabanında Restrict ilişkisi var)
            if (await _categoryRepository.HasQuestionsAsync(model.Id))
            {
                TempData["Error"] = "Bu kategoride sorular olduğu için silinemez! Bunun yerine pasif yapabilirsiniz.";
                return RedirectToAction("Index");
            }
            await _categoryRepository.DeleteAsync(model.Id);
            TempData["Message"] = "Kategori silindi.";
            return RedirectToAction("Index");
        }

        // AJAX: Aktif / Pasif değiştir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return Json(new ResultModel { Status = false, Message = "Kategori bulunamadı." });

            category.IsActive = !category.IsActive;
            await _categoryRepository.UpdateAsync(category);
            return Json(new ResultModel { Status = true, Message = "Durum güncellendi.", Data = category.IsActive });
        }
    }
}
