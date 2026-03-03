using YogaConnect.Data;
using YogaConnect.Models;
using Microsoft.EntityFrameworkCore;

namespace YogaConnect.Repositories
{
    public class LessonRepository : ILessonRepository
    {
        private readonly SampleData _context;
        public LessonRepository(SampleData context) => _context = context;

        public async Task<IEnumerable<Lesson>> GetAllLessonsAsync()
            => await _context.Lessons.ToListAsync();

        public async Task<User?> GetUserWithLessonsAsync(string uname)
            => await _context.Users.Include(u => u.LessonsLearned).FirstOrDefaultAsync(u => u.Uname == uname);

        public async Task<Lesson?> GetLessonWithContentAsync(int lessonId)
            => await _context.Lessons.Include(l => l.LessonContent).FirstOrDefaultAsync(l => l.Id == lessonId);

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();

        public async Task<User> GetOrCreateUserAsync(string uname)
        {
            var user = await _context.Users
                .Include(u => u.LessonsLearned)
                .FirstOrDefaultAsync(u => u.Uname == uname);

            if (user == null)
            {
                user = new User { Uname = uname };
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }
            return user;
        }


    }
}