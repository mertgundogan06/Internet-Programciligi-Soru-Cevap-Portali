using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;
using System.Security.Claims;

namespace SoruCevapPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class QuestionController : Controller
    {
        private readonly QuestionRepository _questionRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly TagRepository _tagRepository;

        public QuestionController(QuestionRepository questionRepository, CategoryRepository categoryRepository,
                                  TagRepository tagRepository)
        {
            _questionRepository = questionRepository;
            _categoryRepository = categoryRepository;
            _tagRepository = tagRepository;
        }

        // Filtre: başlıkta arama, kategori ve durum (aktif/pasif)
        public async Task<IActionResult> Index(string q, int? categoryId, string status)
        {
            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            ViewBag.Q = q;
            ViewBag.CategoryId = categoryId;
            ViewBag.Status = status;

            var questions = await _questionRepository.SearchAsync(q, categoryId, status);
            return View(questions);
        }

        // Soru detayı + cevaplar + cevap ekleme formu
        public async Task<IActionResult> Detail(int id)
        {
            var question = await _questionRepository.GetDetailAsync(id);
            if (question == null)
                return NotFound();

            ViewBag.NewAnswer = new AnswerModel { QuestionId = id };
            return View(question);
        }

        public async Task<IActionResult> Add()
        {
            var model = new QuestionModel { Categories = await GetCategorySelectList() };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(QuestionModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategorySelectList();
                return View(model);
            }

            // ViewModel -> Entity. Soruyu ekleyen kişi: giriş yapmış kullanıcı (cookie'deki Id)
            var question = new Question
            {
                Title = model.Title.Trim(),
                Content = model.Content.Trim(),
                CategoryId = model.CategoryId.Value,
                IsActive = model.IsActive,
                UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)),
                Tags = await _tagRepository.GetOrCreateAsync(model.Tags)
            };
            await _questionRepository.AddAsync(question);

            TempData["Message"] = "Soru eklendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var question = await _questionRepository.GetWithTagsAsync(id);
            if (question == null)
                return NotFound();

            // Entity -> ViewModel
            var model = new QuestionModel
            {
                Id = question.Id,
                Title = question.Title,
                Content = question.Content,
                CategoryId = question.CategoryId,
                IsActive = question.IsActive,
                Tags = string.Join(", ", question.Tags.Select(x => x.Name)),
                Categories = await GetCategorySelectList()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(QuestionModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategorySelectList();
                return View(model);
            }

            var question = await _questionRepository.GetWithTagsAsync(model.Id);
            if (question == null)
                return NotFound();

            question.Title = model.Title.Trim();
            question.Content = model.Content.Trim();
            question.CategoryId = model.CategoryId.Value;
            question.IsActive = model.IsActive;
            question.Tags.Clear();
            foreach (var tag in await _tagRepository.GetOrCreateAsync(model.Tags))
                question.Tags.Add(tag);

            await _questionRepository.UpdateAsync(question);
            TempData["Message"] = "Soru güncellendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null)
                return NotFound();
            return View(question);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Question model)
        {
            await _questionRepository.DeleteAsync(model.Id);
            TempData["Message"] = "Soru ve cevapları silindi.";
            return RedirectToAction("Index");
        }

        // AJAX: soruyu yayından kaldır / yayına al
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null)
                return Json(new ResultModel { Status = false, Message = "Soru bulunamadı." });

            question.IsActive = !question.IsActive;
            await _questionRepository.UpdateAsync(question);
            return Json(new ResultModel { Status = true, Message = "Durum güncellendi.", Data = question.IsActive });
        }

        private async Task<List<SelectListItem>> GetCategorySelectList()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return categories.OrderBy(x => x.Name)
                             .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name })
                             .ToList();
        }
    }
}
