using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnglishLearningSystem.Models.Entities
{
    public class Teacher
    {
        [Key]
        public int TeacherId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        [ForeignKey("School")]
        public int SchoolId { get; set; }
        public School School { get; set; } = null!;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Class> Classes { get; set; } = new List<Class>(); // מורה יכול ללמד כמה כיתות
    }
}
