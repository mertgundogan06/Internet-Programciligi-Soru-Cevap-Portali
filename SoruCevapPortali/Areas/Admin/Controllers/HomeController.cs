using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly QuestionRepository _questionRepository;
        private readonly AnswerRepository _answerRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly TagRepository _tagRepository;
        private readonly UserManager<AppUser> _userManager;

        public HomeController(QuestionRepository questionRepository, AnswerRepository answerRepository,
                              CategoryRepository categoryRepository, TagRepository tagRepository,
                              UserManager<AppUser> userManager)
        {
            _questionRepository = questionRepository;
            _answerRepository = answerRepository;
            _categoryRepository = categoryRepository;
            _tagRepository = tagRepository;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel
            {
                QuestionCount = await _questionRepository.CountAsync(),
                AnswerCount = await _answerRepository.CountAsync(),
                CategoryCount = await _categoryRepository.CountAsync(),
                TagCount = await _tagRepository.CountAsync(),
                UserCount = await _userManager.Users.CountAsync(),
                UnansweredCount = await _questionRepository.Where(x => !x.Answers.Any()).CountAsync(),
                LatestQuestions = await _questionRepository.GetLatestAsync(6),
                LatestAnswers = (await _answerRepository.GetListWithDetailsAsync()).Take(6).ToList()
            };
            return View(model);
        }
    }
}
