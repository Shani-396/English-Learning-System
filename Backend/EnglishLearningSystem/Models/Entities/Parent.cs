using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnglishLearningSystem.Models.Entities
{
    public class Parent
    {
        [Key]
        public int ParentId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation
        public ICollection<ParentStudent> StudentLinks { get; set; } = new List<ParentStudent>();

    }
}
