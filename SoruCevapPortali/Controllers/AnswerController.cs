using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SoruCevapPortali.Hubs;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers
{
    public class AnswerController : Controller
    {
        private readonly AnswerRepository _answerRepository;
        private readonly AnswerVoteRepository _answerVoteRepository;
        private readonly QuestionRepository _questionRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IHubContext<GenelHub> _hubContext;
        private readonly IMapper _mapper;

        public AnswerController(AnswerRepository answerRepository, AnswerVoteRepository answerVoteRepository,
                                QuestionRepository questionRepository, UserManager<AppUser> userManager,
                                IHubContext<GenelHub> hubContext, IMapper mapper)
        {
            _mapper = mapper;
            _answerRepository = answerRepository;
            _answerVoteRepository = answerVoteRepository;
            _questionRepository = questionRepository;
            _userManager = userManager;
            _hubContext = hubContext;
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add([Bind(Prefix = "NewAnswer")] AnswerModel model)
        {
            var question = await _questionRepository.GetByIdAsync(model.QuestionId);
            if (question == null || !question.IsActive)
                return NotFound();

            if (!ModelState.IsValid)
            {
                TempData["Error"] = ModelState.Values.SelectMany(x => x.Errors).FirstOrDefault()?.ErrorMessage;
                TempData["AnswerDraft"] = model.Content;
                return Redirect(Url.Action("Detail", "Question", new { id = model.QuestionId }) + "#cevap-yaz");
            }

            var user = await _userManager.GetUserAsync(User);
            var answer = _mapper.Map<Answer>(model);
            answer.UserId = user.Id;
            await _answerRepository.AddAsync(answer);

            await _hubContext.Clients.Group("Adminler").SendAsync("YeniCevap", new
            {
                questionId = question.Id,
                title = question.Title,
                user = user.UserName,
                date = answer.Created.ToString("dd.MM.yyyy HH:mm")
            });

            TempData["Message"] = "Cevabınız eklendi.";
            return Redirect(Url.Action("Detail", "Question", new { id = model.QuestionId }) + "#cevap-" + answer.Id);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Vote(int id, int value)
        {
            if (!User.Identity.IsAuthenticated)
                return Json(new ResultModel { Status = false, Message = "Oy vermek için giriş yapmalısınız." });

            var answer = await _answerRepository.GetByIdAsync(id);
            if (answer == null)
                return Json(new ResultModel { Status = false, Message = "Cevap bulunamadı." });

            var userId = _userManager.GetUserId(User);
            if (answer.UserId == userId)
                return Json(new ResultModel { Status = false, Message = "Kendi cevabınıza oy veremezsiniz." });

            value = value > 0 ? 1 : -1;
            int score = await _answerVoteRepository.VoteAsync(id, userId, value);
            return Json(new ResultModel { Status = true, Message = "Oyunuz kaydedildi.", Data = score });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accept(int id)
        {
            var answer = await _answerRepository.GetWithQuestionAsync(id);
            if (answer == null)
                return Json(new ResultModel { Status = false, Message = "Cevap bulunamadı." });

            if (answer.Question.UserId != _userManager.GetUserId(User))
                return Json(new ResultModel { Status = false, Message = "Sadece soru sahibi en iyi cevabı seçebilir." });

            bool accepted = await _answerRepository.ToggleAcceptAsync(answer);
            return Json(new ResultModel
            {
                Status = true,
                Message = accepted ? "En iyi cevap olarak işaretlendi." : "İşaret kaldırıldı.",
                Data = accepted
            });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var answer = await _answerRepository.GetByIdAsync(id);
            if (answer == null)
                return Json(new ResultModel { Status = false, Message = "Cevap bulunamadı." });

            if (answer.UserId != _userManager.GetUserId(User))
                return Json(new ResultModel { Status = false, Message = "Sadece kendi cevabınızı silebilirsiniz." });

            await _answerRepository.DeleteAsync(id);
            return Json(new ResultModel { Status = true, Message = "Cevabınız silindi." });
        }
    }
}
