using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Data;
using SoruCevapPortali.Models;

namespace SoruCevapPortali.Repositories
{
    public class UserRepository : GenericRepository<User>
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        // Giriş için: kullanıcı adı veya e-posta ile arama
        public async Task<User> GetByUserNameOrEmailAsync(string value)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.UserName == value || x.Email == value);
        }

        // Kullanıcılar sayfası: soru ve cevap sayıları ile birlikte
        public async Task<List<User>> GetListWithCountsAsync()
        {
            return await _dbSet.Include(x => x.Questions)
                               .Include(x => x.Answers)
                               .AsSplitQuery()
                               .OrderBy(x => x.UserName)
                               .ToListAsync();
        }

        // Aynı kullanıcı adı / e-posta başka bir kullanıcıda var mı? (id: düzenlenen kullanıcı hariç)
        public async Task<bool> UserNameExistsAsync(string userName, int id = 0)
        {
            return await _dbSet.AnyAsync(x => x.UserName == userName && x.Id != id);
        }

        public async Task<bool> EmailExistsAsync(string email, int id = 0)
        {
            return await _dbSet.AnyAsync(x => x.Email == email && x.Id != id);
        }

        // Kullanıcı silinmeden önce ona ait cevaplar ve sorular silinir
        // (veritabanında kullanıcı ilişkileri Restrict olduğu için).
        public async Task DeleteWithContentAsync(int id)
        {
            var answers = await _context.Answers.Where(x => x.UserId == id).ToListAsync();
            _context.Answers.RemoveRange(answers);

            // Sorular silinince başkalarının bu sorulara yazdığı cevaplar da (cascade) silinir
            var questions = await _context.Questions.Where(x => x.UserId == id).ToListAsync();
            _context.Questions.RemoveRange(questions);

            var user = await _dbSet.FindAsync(id);
            if (user != null)
                _dbSet.Remove(user);

            await _context.SaveChangesAsync();
        }
    }
}
