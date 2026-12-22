using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Data;
using SoruCevapPortali.Models;

namespace SoruCevapPortali.Repositories
{
    public class AnswerVoteRepository : GenericRepository<AnswerVote>
    {
        public AnswerVoteRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<int> VoteAsync(int answerId, string userId, int value)
        {
            var vote = await _dbSet.FirstOrDefaultAsync(x => x.AnswerId == answerId && x.UserId == userId);
            if (vote == null)
            {
                await _dbSet.AddAsync(new AnswerVote { AnswerId = answerId, UserId = userId, Value = value });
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

            return await _dbSet.Where(x => x.AnswerId == answerId).SumAsync(x => x.Value);
        }
    }
}
