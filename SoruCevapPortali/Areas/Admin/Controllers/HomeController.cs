using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Areas.Admin.Controllers
{
    // [Area("Admin")]: bu controller /Admin/... adresinden çalışır ve Areas/Admin/Views altındaki view'ları kullanır.
    // [Authorize(Roles = "Admin")]: sadece cookie'sinde "Admin" rolü olan kullanıcılar girebilir.
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly QuestionRepository _questionRepository;
        private readonly AnswerRepository _answerRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly TagRepository _tagRepository;
        private readonly UserRepository _userRepository;

        public HomeController(QuestionRepository questionRepository, AnswerRepository answerRepository,
                              CategoryRepository categoryRepository, TagRepository tagRepository,
                              UserRepository userRepository)
        {
            _questionRepository = questionRepository;
            _answerRepository = answerRepository;
            _categoryRepository = categoryRepository;
            _tagRepository = tagRepository;
            _userRepository = userRepository;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel
            {
                QuestionCount = await _questionRepository.CountAsync(),
                AnswerCount = await _answerRepository.CountAsync(),
                CategoryCount = await _categoryRepository.CountAsync(),
                TagCount = await _tagRepository.CountAsync(),
                UserCount = await _userRepository.CountAsync(),
                UnansweredCount = await _questionRepository.UnansweredCountAsync(),
                LatestQuestions = await _questionRepository.GetLatestAsync(6),
                LatestAnswers = await _answerRepository.GetLatestAsync(6)
            };
            return View(model);
        }
    }
}
