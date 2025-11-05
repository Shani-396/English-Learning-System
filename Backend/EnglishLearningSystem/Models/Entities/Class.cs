using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnglishLearningSystem.Models.Entities
{
    public class Class
    {
        [Key]
        public int ClassId { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        [ForeignKey("School")]
        public int SchoolId { get; set; }
        public School School { get; set; } = null!;

        [ForeignKey("Level")]
        public int LevelId { get; set; }
        public Level Level { get; set; } = null!;

        [ForeignKey("Teacher")]
        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; } = null!;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
