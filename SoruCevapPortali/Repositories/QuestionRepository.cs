using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Data;
using SoruCevapPortali.Models;

namespace SoruCevapPortali.Repositories
{
    public class QuestionRepository : GenericRepository<Question>
    {
        public QuestionRepository(AppDbContext context) : base(context)
        {
        }

        // Liste sayfaları için ilişkili tabloları (Include) birlikte getirir.
        public IQueryable<Question> GetListQuery()
        {
            return _dbSet.Include(x => x.User)
                         .Include(x => x.Category)
                         .Include(x => x.Tags)
                         .Include(x => x.Answers)
                         .AsSplitQuery();
        }

        // Admin soru listesi: başlık araması + kategori + durum filtresi
        public async Task<List<Question>> SearchAsync(string q, int? categoryId, string status)
        {
            var query = GetListQuery();

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(x => x.Title.Contains(q));
            if (categoryId.HasValue)
                query = query.Where(x => x.CategoryId == categoryId.Value);
            if (status == "aktif")
                query = query.Where(x => x.IsActive);
            else if (status == "pasif")
                query = query.Where(x => !x.IsActive);

            return await query.OrderByDescending(x => x.Created).ToListAsync();
        }

        // Detay: soru + kategori + etiketler + cevaplar ve cevapların kullanıcıları
        public async Task<Question> GetDetailAsync(int id)
        {
            return await _dbSet.Include(x => x.User)
                               .Include(x => x.Category)
                               .Include(x => x.Tags)
                               .Include(x => x.Answers).ThenInclude(a => a.User)
                               .AsSplitQuery()
                               .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Question> GetWithTagsAsync(int id)
        {
            return await _dbSet.Include(x => x.Tags).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Question>> GetLatestAsync(int count)
        {
            return await _dbSet.Include(x => x.User).Include(x => x.Category)
                               .OrderByDescending(x => x.Created)
                               .Take(count)
                               .ToListAsync();
        }

        public async Task<int> UnansweredCountAsync()
        {
            return await _dbSet.CountAsync(x => !x.Answers.Any());
        }
    }
}
