using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Data;
using SoruCevapPortali.Models;

namespace SoruCevapPortali.Repositories
{
    public class CategoryRepository : GenericRepository<Category>
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Category>> GetActiveListAsync()
        {
            return await _dbSet.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync();
        }

        // Kategoriler + her kategorideki aktif soru sayısı (yan menü için)
        public async Task<List<Category>> GetListWithQuestionsAsync()
        {
            return await _dbSet.Include(x => x.Questions).OrderBy(x => x.Name).ToListAsync();
        }

        public async Task<bool> HasQuestionsAsync(int id)
        {
            return await _context.Questions.AnyAsync(x => x.CategoryId == id);
        }
    }
}
