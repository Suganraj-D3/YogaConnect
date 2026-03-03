using YogaConnect.Models;
using YogaConnect.Repositories;
using YogaConnect.Services.interfaces;

namespace YogaConnect.Services
{
    public class LessonServices : ILessonServices
    {
        private readonly ILessonRepository _repo;
        public LessonServices(ILessonRepository repo) => _repo = repo;

        public async Task<IEnumerable<string>> GetAllLessonTitlesAsync()
        {
            var lessons = await _repo.GetAllLessonsAsync();
            return lessons.Select(l => l.Title);
        }

        public async Task<int?> GetUserLearningCountAsync(string uname)
        {
            var user = await _repo.GetUserWithLessonsAsync(uname);
            return user?.LearningCount;
        }

        public async Task<bool> ClearUserProgressAsync(string uname)
        {
            var user = await _repo.GetUserWithLessonsAsync(uname);
            if (user == null) return false;

            user.LessonsLearned.Clear();
            await _repo.SaveChangesAsync();
            return true;
        }

        public async Task<(object? Result, string? Error)> MarkLessonAsLearnedAsync(string uname, int lessonId)
        {
            var user = await _repo.GetUserWithLessonsAsync(uname);
            var lesson = await _repo.GetLessonWithContentAsync(lessonId);

            if (user == null || lesson == null)
                return (null, "User or Lesson not found.");

            if (user.LessonsLearned.Any(l => l.Id == lessonId))
            {
                return (null, "You cannot increase your count for a visited lesson.");
            }

            user.LessonsLearned.Add(lesson);
            await _repo.SaveChangesAsync();

            return (new
            {
                lesson.Title,
                Course_content = lesson.LessonContent?.Course_content,
                TotalCount = user.LearningCount
            }, null);
        }

        public async Task<User> EnsureUserExistsAsync(string uname)
        {
            return await _repo.GetOrCreateUserAsync(uname);
        }


    }
}