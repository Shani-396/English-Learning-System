using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnglishLearningSystem.Models.Entities
{
    public enum StudentStatus
    {
        Active,
        Suspended,
        Alumni
    }

    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        [ForeignKey("School")]
        public int SchoolId { get; set; }
        public School School { get; set; } = null!;

        [ForeignKey("Class")]
        public int ClassId { get; set; }
        public Class Class { get; set; } = null!;

        [Required]
        public StudentStatus Status { get; set; } = StudentStatus.Active;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<ParentStudent> ParentLinks { get; set; } = new List<ParentStudent>();
    }
}
