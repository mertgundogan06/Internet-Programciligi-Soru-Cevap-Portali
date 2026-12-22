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

        public async Task<Answer> GetWithQuestionAsync(int id)
        {
            return await _dbSet.Include(x => x.Question).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Answer>> GetListWithDetailsAsync()
        {
            return await _dbSet.Include(x => x.User)
                               .Include(x => x.Question)
                               .OrderByDescending(x => x.Created)
                               .ToListAsync();
        }

        public async Task<List<Answer>> GetByUserAsync(string userId)
        {
            return await _dbSet.Include(x => x.Question)
                               .Include(x => x.Votes)
                               .Where(x => x.UserId == userId && x.IsActive)
                               .OrderByDescending(x => x.Created)
                               .ToListAsync();
        }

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
