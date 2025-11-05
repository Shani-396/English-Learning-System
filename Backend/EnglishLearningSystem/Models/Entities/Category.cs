using System.ComponentModel.DataAnnotations;

namespace EnglishLearningSystem.Models.Entities
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        // Navigation
      //  public virtual ICollection<Lesson>? Lessons { get; set; }
    }
}
