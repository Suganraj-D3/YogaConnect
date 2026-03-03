using System.ComponentModel.DataAnnotations.Schema;

namespace YogaConnect.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Uname { get; set; } = string.Empty;
        public List<Lesson> LessonsLearned { get; set; } = new();

        [NotMapped]
        public int LearningCount => LessonsLearned.Count;
    }
}