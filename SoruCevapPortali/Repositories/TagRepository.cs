using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Data;
using SoruCevapPortali.Models;

namespace SoruCevapPortali.Repositories
{
    public class TagRepository : GenericRepository<Tag>
    {
        public TagRepository(AppDbContext context) : base(context)
        {
        }

        // "csharp, mvc, ef core" şeklindeki metni etiket listesine çevirir.
        // Veritabanında olmayan etiketleri yeni oluşturur, olanları tekrar kullanır.
        public async Task<List<Tag>> GetOrCreateAsync(string tagText)
        {
            var result = new List<Tag>();
            if (string.IsNullOrWhiteSpace(tagText))
                return result;

            var names = tagText.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                               .Select(x => x.ToLowerInvariant().Replace(" ", "-"))   // Invariant: Türkçe kültürde "I" -> "ı" olmasın
                               .Where(x => x.Length <= 30)
                               .Distinct()
                               .Take(5)
                               .ToList();

            foreach (var name in names)
            {
                var tag = await _dbSet.FirstOrDefaultAsync(x => x.Name == name);
                if (tag == null)
                {
                    tag = new Tag { Name = name };
                    await _dbSet.AddAsync(tag);
                }
                result.Add(tag);
            }
            return result;
        }

        // En çok kullanılan etiketler
        public async Task<List<Tag>> GetPopularAsync(int count)
        {
            return await _dbSet.Include(x => x.Questions)
                               .Where(x => x.Questions.Any())
                               .OrderByDescending(x => x.Questions.Count)
                               .Take(count)
                               .ToListAsync();
        }

        public async Task<List<Tag>> GetListWithCountAsync()
        {
            return await _dbSet.Include(x => x.Questions).OrderBy(x => x.Name).ToListAsync();
        }
    }
}
