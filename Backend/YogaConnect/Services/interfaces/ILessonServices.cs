using YogaConnect.Models;

namespace YogaConnect.Services.interfaces
{
    public interface ILessonServices
    {
        Task<IEnumerable<string>> GetAllLessonTitlesAsync();
        Task<int?> GetUserLearningCountAsync(string uname);
        Task<bool> ClearUserProgressAsync(string uname);
        Task<(object? Result, string? Error)> MarkLessonAsLearnedAsync(string uname, int lessonId);

        Task<User> EnsureUserExistsAsync(string uname);

    }
}