using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnglishLearningSystem.Models.Entities
{
    public class ParentStudent
    {
        [Key, Column(Order = 0)]
        [ForeignKey("Parent")]
        public int ParentId { get; set; }
        public Parent Parent { get; set; } = null!;

        [Key, Column(Order = 1)]
        [ForeignKey("Student")]
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
