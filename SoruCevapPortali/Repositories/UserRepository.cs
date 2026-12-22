using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Data;
using SoruCevapPortali.Models;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Repositories
{
    public class UserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> GetPointAsync(string userId)
        {
            int questionUp = await _context.QuestionVotes.CountAsync(x => x.Question.UserId == userId && x.Value > 0);
            int questionDown = await _context.QuestionVotes.CountAsync(x => x.Question.UserId == userId && x.Value < 0);
            int answerUp = await _context.AnswerVotes.CountAsync(x => x.Answer.UserId == userId && x.Value > 0);
            int answerDown = await _context.AnswerVotes.CountAsync(x => x.Answer.UserId == userId && x.Value < 0);
            int accepted = await _context.Answers.CountAsync(x => x.UserId == userId && x.IsAccepted);

            int point = questionUp * 5 + answerUp * 10 + accepted * 15 - (questionDown + answerDown) * 2;
            return point < 0 ? 0 : point;
        }

        public async Task<List<TopUserModel>> GetTopUsersAsync(int count)
        {
            var list = await _context.Answers
                .Where(x => x.IsActive)
                .GroupBy(x => x.UserId)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(count)
                .ToListAsync();

            var ids = list.Select(x => x.UserId).ToList();
            var users = await _context.Users.Where(x => ids.Contains(x.Id)).ToListAsync();

            return list.Select(x => new TopUserModel
            {
                UserName = users.FirstOrDefault(u => u.Id == x.UserId)?.UserName,
                FullName = users.FirstOrDefault(u => u.Id == x.UserId)?.FullName,
                AnswerCount = x.Count
            }).Where(x => x.UserName != null).ToList();
        }

        public async Task<int> GetQuestionCountAsync(string userId)
        {
            return await _context.Questions.CountAsync(x => x.UserId == userId);
        }

        public async Task<int> GetAnswerCountAsync(string userId)
        {
            return await _context.Answers.CountAsync(x => x.UserId == userId);
        }

        public async Task DeleteUserContentAsync(string userId)
        {
            var questionVotes = await _context.QuestionVotes.Where(x => x.UserId == userId).ToListAsync();
            _context.QuestionVotes.RemoveRange(questionVotes);

            var answerVotes = await _context.AnswerVotes.Where(x => x.UserId == userId).ToListAsync();
            _context.AnswerVotes.RemoveRange(answerVotes);

            var answers = await _context.Answers.Where(x => x.UserId == userId).ToListAsync();
            _context.Answers.RemoveRange(answers);

            var questions = await _context.Questions.Where(x => x.UserId == userId).ToListAsync();
            _context.Questions.RemoveRange(questions);

            await _context.SaveChangesAsync();
        }
    }
}
