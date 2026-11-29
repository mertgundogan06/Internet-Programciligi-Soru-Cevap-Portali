using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class TagController : Controller
    {
        private readonly TagRepository _tagRepository;

        public TagController(TagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public async Task<IActionResult> Index()
        {
            var tags = await _tagRepository.GetListWithCountAsync();
            return View(tags);
        }

        // AJAX: etiketi sil (sorulardan da kaldırılır, sorular silinmez)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _tagRepository.DeleteAsync(id);
            return Json(new ResultModel { Status = true, Message = "Etiket silindi." });
        }
    }
}
