namespace YogaConnect.Models
{
    public class Lesson
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int? Lesson_Id { get; set; }
        public LessonContent LessonContent { get; set; } = null!;
        public List<User> Users { get; set; } = new();
    }
}