using Microsoft.EntityFrameworkCore;
using YogaConnect.Models;

namespace YogaConnect.Data
{
    public class SampleData : DbContext
    {
        public SampleData(DbContextOptions<SampleData> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Lesson>()
                .HasOne(l => l.LessonContent)
                .WithMany(lc => lc.Lessons)
                .HasForeignKey(l => l.Lesson_Id);
        }

        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<LessonContent> LessonContents { get; set; }
        public DbSet<User> Users { get; set; }
    }
}