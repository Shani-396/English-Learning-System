using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnglishLearningSystem.Models.Entities
{
    public class Lesson
    {
        [Key]
        public int LessonId { get; set; }

        [Required]
        public string Title { get; set; } = null!;

        [ForeignKey("Level")]
        public int LevelId { get; set; }
        public Level Level { get; set; } = null!;

        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        //לא נכון לעשות כמערך
        public string[] Vocabulary { get; set; } = Array.Empty<string>();
        // public ICollection<VocabularyWord> Vocabulary { get; set; } = new List<VocabularyWord>();

        public string Grammar { get; set; } = null!;
        public string Reading { get; set; } = null!;

        // Navigation

        // public virtual ICollection<Exercise>? Exercises { get; set; }
        //  public virtual ICollection<Game>? Games { get; set; }
    }
}
