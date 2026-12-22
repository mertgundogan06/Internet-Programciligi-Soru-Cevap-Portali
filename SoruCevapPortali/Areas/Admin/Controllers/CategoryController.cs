using AutoMapper;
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
        private readonly IMapper _mapper;

        public CategoryController(CategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.GetListWithQuestionsAsync();
            var model = _mapper.Map<List<CategoryModel>>(categories);
            return View(model);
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
            var category = _mapper.Map<Category>(model);
            await _categoryRepository.AddAsync(category);
            TempData["Message"] = "Kategori eklendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return NotFound();

            var model = _mapper.Map<CategoryModel>(category);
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

            _mapper.Map(model, category);
            await _categoryRepository.UpdateAsync(category);
            TempData["Message"] = "Kategori güncellendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return NotFound();
            return View(_mapper.Map<CategoryModel>(category));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(CategoryModel model)
        {
            if (await _categoryRepository.HasQuestionsAsync(model.Id))
            {
                TempData["Error"] = "Bu kategoride sorular olduğu için silinemez! Bunun yerine pasif yapabilirsiniz.";
                return RedirectToAction("Index");
            }
            await _categoryRepository.DeleteAsync(model.Id);
            TempData["Message"] = "Kategori silindi.";
            return RedirectToAction("Index");
        }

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
