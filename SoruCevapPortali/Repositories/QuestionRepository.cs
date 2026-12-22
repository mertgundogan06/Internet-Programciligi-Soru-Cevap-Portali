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

        public IQueryable<Question> GetListQuery()
        {
            return _dbSet.Include(x => x.User)
                         .Include(x => x.Category)
                         .Include(x => x.Tags)
                         .Include(x => x.Answers)
                         .Include(x => x.Votes)
                         .AsSplitQuery();
        }

        public IQueryable<Question> Search(string q, int? categoryId, string tag, string sort)
        {
            var query = GetListQuery().Where(x => x.IsActive);

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(x => x.Title.Contains(q) || x.Content.Contains(q));

            if (categoryId.HasValue)
                query = query.Where(x => x.CategoryId == categoryId.Value);

            if (!string.IsNullOrWhiteSpace(tag))
                query = query.Where(x => x.Tags.Any(t => t.Name == tag));

            switch (sort)
            {
                case "populer":
                    query = query.OrderByDescending(x => x.Votes.Sum(v => v.Value)).ThenByDescending(x => x.ViewCount);
                    break;
                case "cevapsiz":
                    query = query.Where(x => !x.Answers.Any(a => a.IsActive)).OrderByDescending(x => x.Created);
                    break;
                case "cozulmus":
                    query = query.Where(x => x.Answers.Any(a => a.IsAccepted)).OrderByDescending(x => x.Created);
                    break;
                default:
                    query = query.OrderByDescending(x => x.Created);
                    break;
            }
            return query;
        }

        public async Task<Question> GetDetailAsync(int id)
        {
            return await _dbSet.Include(x => x.User)
                               .Include(x => x.Category)
                               .Include(x => x.Tags)
                               .Include(x => x.Votes)
                               .Include(x => x.Answers).ThenInclude(a => a.User)
                               .Include(x => x.Answers).ThenInclude(a => a.Votes)
                               .AsSplitQuery()
                               .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Question> GetWithTagsAsync(int id)
        {
            return await _dbSet.Include(x => x.Tags).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task IncreaseViewCountAsync(int id)
        {
            var question = await _dbSet.FindAsync(id);
            if (question != null)
            {
                question.ViewCount++;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Question>> GetByUserAsync(string userId)
        {
            return await GetListQuery().Where(x => x.UserId == userId && x.IsActive)
                                       .OrderByDescending(x => x.Created)
                                       .ToListAsync();
        }

        public async Task<List<Question>> GetLatestAsync(int count)
        {
            return await _dbSet.Include(x => x.User).Include(x => x.Category)
                               .OrderByDescending(x => x.Created)
                               .Take(count)
                               .ToListAsync();
        }
    }
}
