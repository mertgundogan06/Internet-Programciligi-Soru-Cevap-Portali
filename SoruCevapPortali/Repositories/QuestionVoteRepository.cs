using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Data;
using SoruCevapPortali.Models;

namespace SoruCevapPortali.Repositories
{
    public class QuestionVoteRepository : GenericRepository<QuestionVote>
    {
        public QuestionVoteRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<int> VoteAsync(int questionId, string userId, int value)
        {
            var vote = await _dbSet.FirstOrDefaultAsync(x => x.QuestionId == questionId && x.UserId == userId);
            if (vote == null)
            {
                await _dbSet.AddAsync(new QuestionVote { QuestionId = questionId, UserId = userId, Value = value });
            }
            else if (vote.Value == value)
            {
                _dbSet.Remove(vote);
            }
            else
            {
                vote.Value = value;
                vote.Updated = DateTime.Now;
            }
            await _context.SaveChangesAsync();

            return await _dbSet.Where(x => x.QuestionId == questionId).SumAsync(x => x.Value);
        }
    }
}
