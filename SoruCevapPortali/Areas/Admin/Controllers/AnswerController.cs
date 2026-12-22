using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AnswerController : Controller
    {
        private readonly AnswerRepository _answerRepository;

        public AnswerController(AnswerRepository answerRepository)
        {
            _answerRepository = answerRepository;
        }

        public async Task<IActionResult> Index()
        {
            var answers = await _answerRepository.GetListWithDetailsAsync();
            return View(answers);
        }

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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _answerRepository.DeleteAsync(id);
            return Json(new ResultModel { Status = true, Message = "Cevap silindi." });
        }
    }
}
