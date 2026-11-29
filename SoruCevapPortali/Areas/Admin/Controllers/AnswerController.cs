using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;
using System.Security.Claims;

namespace SoruCevapPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AnswerController : Controller
    {
        private readonly AnswerRepository _answerRepository;
        private readonly QuestionRepository _questionRepository;

        public AnswerController(AnswerRepository answerRepository, QuestionRepository questionRepository)
        {
            _answerRepository = answerRepository;
            _questionRepository = questionRepository;
        }

        public async Task<IActionResult> Index()
        {
            var answers = await _answerRepository.GetListWithDetailsAsync();
            return View(answers);
        }

        // Soru detay sayfasındaki formdan cevap ekleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(AnswerModel model)
        {
            var question = await _questionRepository.GetByIdAsync(model.QuestionId);
            if (question == null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                TempData["Error"] = ModelState.Values.SelectMany(x => x.Errors).FirstOrDefault()?.ErrorMessage;
                return RedirectToAction("Detail", "Question", new { id = model.QuestionId });
            }

            var answer = new Answer
            {
                QuestionId = model.QuestionId,
                Content = model.Content.Trim(),
                UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier))
            };
            await _answerRepository.AddAsync(answer);

            TempData["Message"] = "Cevap eklendi.";
            return RedirectToAction("Detail", "Question", new { id = model.QuestionId });
        }

        // AJAX: cevabı gizle / göster
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var answer = await _answerRepository.GetByIdAsync(id);
            if (answer == null)
                return Json(new ResultModel { Status = false, Message = "Cevap bulunamadı." });

            answer.IsActive = !answer.IsActive;
            await _answerRepository.UpdateAsync(answer);
            return Json(new ResultModel { Status = true, Message = "Durum güncellendi.", Data = answer.IsActive });
        }

        // AJAX: en iyi cevap olarak işaretle / işareti kaldır
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accept(int id)
        {
            var answer = await _answerRepository.GetByIdAsync(id);
            if (answer == null)
                return Json(new ResultModel { Status = false, Message = "Cevap bulunamadı." });

            bool accepted = await _answerRepository.ToggleAcceptAsync(answer);
            return Json(new ResultModel
            {
                Status = true,
                Message = accepted ? "En iyi cevap olarak işaretlendi." : "İşaret kaldırıldı.",
                Data = accepted
            });
        }

        // AJAX: cevabı sil
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _answerRepository.DeleteAsync(id);
            return Json(new ResultModel { Status = true, Message = "Cevap silindi." });
        }
    }
}
