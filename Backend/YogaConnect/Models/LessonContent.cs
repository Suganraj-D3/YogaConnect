namespace YogaConnect.Models
{
    public class LessonContent
    {
        public int Id { get; set; }
        public string Course_content { get; set; } = string.Empty;
        public List<Lesson> Lessons { get; set; } = new();
    }
}