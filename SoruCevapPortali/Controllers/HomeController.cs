using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;
using System.Diagnostics;

namespace SoruCevapPortali.Controllers
{
    public class HomeController : Controller
    {
        private readonly QuestionRepository _questionRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly TagRepository _tagRepository;
        private readonly UserRepository _userRepository;

        private const int PageSize = 10;

        public HomeController(QuestionRepository questionRepository, CategoryRepository categoryRepository,
                              TagRepository tagRepository, UserRepository userRepository)
        {
            _questionRepository = questionRepository;
            _categoryRepository = categoryRepository;
            _tagRepository = tagRepository;
            _userRepository = userRepository;
        }

        public async Task<IActionResult> Index(string q, int? categoryId, string tag, string sort, int page = 1)
        {
            var query = _questionRepository.Search(q, categoryId, tag, sort);

            var model = new QuestionListViewModel
            {
                Q = q,
                CategoryId = categoryId,
                Tag = tag,
                Sort = sort,
                Page = page < 1 ? 1 : page
            };

            model.TotalCount = await query.CountAsync();
            model.TotalPages = (int)Math.Ceiling(model.TotalCount / (double)PageSize);
            model.Questions = await query.Skip((model.Page - 1) * PageSize).Take(PageSize).ToListAsync();

            model.Categories = await _categoryRepository.GetActiveListAsync();
            model.PopularTags = await _tagRepository.GetPopularAsync(15);
            model.TopUsers = await _userRepository.GetTopUsersAsync(5);

            if (!string.IsNullOrWhiteSpace(q))
                model.Title = $"\"{q}\" için arama sonuçları";
            else if (categoryId.HasValue)
                model.Title = model.Categories.FirstOrDefault(x => x.Id == categoryId)?.Name ?? "Kategori";
            else if (!string.IsNullOrWhiteSpace(tag))
                model.Title = $"#{tag} etiketli sorular";

            return View(model);
        }

        public async Task<IActionResult> Tags()
        {
            var tags = await _tagRepository.GetListWithCountAsync();
            return View(tags);
        }

        public IActionResult About()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
