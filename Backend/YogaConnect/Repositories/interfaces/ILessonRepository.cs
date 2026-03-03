using YogaConnect.Models;

namespace YogaConnect.Repositories
{
    public interface ILessonRepository
    {
        Task<IEnumerable<Lesson>> GetAllLessonsAsync();
        Task<User?> GetUserWithLessonsAsync(string uname);
        Task<Lesson?> GetLessonWithContentAsync(int lessonId);
        Task SaveChangesAsync();

        Task<User> GetOrCreateUserAsync(string uname);

    }
}