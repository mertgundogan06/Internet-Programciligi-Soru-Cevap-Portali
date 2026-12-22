using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using SoruCevapPortali.Hubs;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers
{
    public class QuestionController : Controller
    {
        private readonly QuestionRepository _questionRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly TagRepository _tagRepository;
        private readonly QuestionVoteRepository _questionVoteRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IHubContext<GenelHub> _hubContext;
        private readonly IMapper _mapper;

        public QuestionController(QuestionRepository questionRepository, CategoryRepository categoryRepository,
                                  TagRepository tagRepository, QuestionVoteRepository questionVoteRepository,
                                  UserManager<AppUser> userManager, IHubContext<GenelHub> hubContext, IMapper mapper)
        {
            _mapper = mapper;
            _questionRepository = questionRepository;
            _categoryRepository = categoryRepository;
            _tagRepository = tagRepository;
            _questionVoteRepository = questionVoteRepository;
            _userManager = userManager;
            _hubContext = hubContext;
        }

        public async Task<IActionResult> Detail(int id)
        {
            var question = await _questionRepository.GetDetailAsync(id);
            if (question == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);
            bool isOwner = userId != null && question.UserId == userId;

            if (!question.IsActive && !isOwner && !User.IsInRole("Admin"))
                return NotFound();

            await _questionRepository.IncreaseViewCountAsync(id);

            var model = new QuestionDetailViewModel
            {
                Question = question,
                IsOwner = isOwner,
                CurrentUserId = userId,
                QuestionScore = question.Votes.Sum(x => x.Value),
                NewAnswer = new AnswerModel { QuestionId = id, Content = TempData["AnswerDraft"] as string },
                Answers = question.Answers
                    .Where(x => x.IsActive || x.UserId == userId)
                    .OrderByDescending(x => x.IsAccepted)
                    .ThenByDescending(x => x.Votes.Sum(v => v.Value))
                    .ThenBy(x => x.Created)
                    .ToList()
            };

            if (userId != null)
            {
                model.MyQuestionVote = question.Votes.FirstOrDefault(x => x.UserId == userId)?.Value ?? 0;
                foreach (var answer in model.Answers)
                {
                    var vote = answer.Votes.FirstOrDefault(x => x.UserId == userId);
                    if (vote != null)
                        model.MyAnswerVotes[answer.Id] = vote.Value;
                }
            }

            return View(model);
        }

        [Authorize]
        public async Task<IActionResult> Ask()
        {
            var model = new QuestionModel();
            model.Categories = await GetCategorySelectList();
            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ask(QuestionModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategorySelectList();
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);

            var question = _mapper.Map<Question>(model);
            question.UserId = user.Id;
            question.Tags = await _tagRepository.GetOrCreateAsync(model.Tags);
            await _questionRepository.AddAsync(question);

            await _hubContext.Clients.Group("Adminler").SendAsync("YeniSoru", new
            {
                id = question.Id,
                title = question.Title,
                user = user.UserName,
                date = question.Created.ToString("dd.MM.yyyy HH:mm")
            });

            TempData["Message"] = "Sorunuz başarıyla yayınlandı.";
            return RedirectToAction("Detail", new { id = question.Id });
        }

        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var question = await _questionRepository.GetWithTagsAsync(id);
            if (question == null)
                return NotFound();
            if (question.UserId != _userManager.GetUserId(User))
                return Forbid();

            var model = _mapper.Map<QuestionModel>(question);
            model.Categories = await GetCategorySelectList();
            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(QuestionModel model)
        {
            var question = await _questionRepository.GetWithTagsAsync(model.Id);
            if (question == null)
                return NotFound();
            if (question.UserId != _userManager.GetUserId(User))
                return Forbid();

            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategorySelectList();
                return View(model);
            }

            _mapper.Map(model, question);
            question.Tags.Clear();
            foreach (var tag in await _tagRepository.GetOrCreateAsync(model.Tags))
                question.Tags.Add(tag);

            await _questionRepository.UpdateAsync(question);

            TempData["Message"] = "Sorunuz güncellendi.";
            return RedirectToAction("Detail", new { id = question.Id });
        }

        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null)
                return NotFound();
            if (question.UserId != _userManager.GetUserId(User))
                return Forbid();
            return View(question);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Question model)
        {
            var question = await _questionRepository.GetByIdAsync(model.Id);
            if (question == null)
                return NotFound();
            if (question.UserId != _userManager.GetUserId(User))
                return Forbid();

            await _questionRepository.DeleteAsync(question.Id);
            TempData["Message"] = "Sorunuz silindi.";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Vote(int id, int value)
        {
            if (!User.Identity.IsAuthenticated)
                return Json(new ResultModel { Status = false, Message = "Oy vermek için giriş yapmalısınız." });

            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null)
                return Json(new ResultModel { Status = false, Message = "Soru bulunamadı." });

            var userId = _userManager.GetUserId(User);
            if (question.UserId == userId)
                return Json(new ResultModel { Status = false, Message = "Kendi sorunuza oy veremezsiniz." });

            value = value > 0 ? 1 : -1;
            int score = await _questionVoteRepository.VoteAsync(id, userId, value);
            return Json(new ResultModel { Status = true, Message = "Oyunuz kaydedildi.", Data = score });
        }

        private async Task<List<SelectListItem>> GetCategorySelectList()
        {
            var categories = await _categoryRepository.GetActiveListAsync();
            return categories.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList();
        }
    }
}
