using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class QuestionController : Controller
    {
        private readonly QuestionRepository _questionRepository;
        private readonly CategoryRepository _categoryRepository;

        public QuestionController(QuestionRepository questionRepository, CategoryRepository categoryRepository)
        {
            _questionRepository = questionRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<IActionResult> Index(string q, int? categoryId, string status)
        {
            var query = _questionRepository.GetListQuery();

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(x => x.Title.Contains(q));
            if (categoryId.HasValue)
                query = query.Where(x => x.CategoryId == categoryId);
            if (status == "aktif")
                query = query.Where(x => x.IsActive);
            else if (status == "pasif")
                query = query.Where(x => !x.IsActive);

            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            ViewBag.Q = q;
            ViewBag.CategoryId = categoryId;
            ViewBag.Status = status;

            var questions = await query.OrderByDescending(x => x.Created).ToListAsync();
            return View(questions);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var question = await _questionRepository.GetDetailAsync(id);
            if (question == null)
                return NotFound();
            return View(question);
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
    }
}
