using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace EnglishLearningSystem.Models.Entities
{
    public class Level
    {
        [Key]
        public int LevelId { get; set; }

        [Required]
        public string Name { get; set; } = null!; // Beginner, Intermediate, Advanced

        public int OrderIndex { get; set; }

        // Navigation
        public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();

       // public ICollection<Class> Classes { get; set; } = new List<Class>();
    }
}
