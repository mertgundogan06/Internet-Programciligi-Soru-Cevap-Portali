using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Data;
using SoruCevapPortali.Models;

namespace SoruCevapPortali.Repositories
{
    public class AnswerRepository : GenericRepository<Answer>
    {
        public AnswerRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Answer>> GetListWithDetailsAsync()
        {
            return await _dbSet.Include(x => x.User)
                               .Include(x => x.Question)
                               .OrderByDescending(x => x.Created)
                               .ToListAsync();
        }

        public async Task<List<Answer>> GetLatestAsync(int count)
        {
            return await _dbSet.Include(x => x.User)
                               .Include(x => x.Question)
                               .OrderByDescending(x => x.Created)
                               .Take(count)
                               .ToListAsync();
        }

        // Bir soruda sadece bir cevap "en iyi cevap" olabilir.
        // Seçilen cevap zaten kabul edilmişse işaret kaldırılır (aç/kapa).
        public async Task<bool> ToggleAcceptAsync(Answer answer)
        {
            bool newValue = !answer.IsAccepted;
            var others = await _dbSet.Where(x => x.QuestionId == answer.QuestionId && x.IsAccepted).ToListAsync();
            foreach (var item in others)
                item.IsAccepted = false;

            answer.IsAccepted = newValue;
            answer.Updated = DateTime.Now;
            await _context.SaveChangesAsync();
            return newValue;
        }
    }
}
