using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Claims;

namespace EnglishLearningSystem.Models.Entities
{
    public class School
    {
        [Key]
        public int SchoolId { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        public string? Address { get; set; }

        [ForeignKey("SchoolManager")]
        public int? SchoolManagerId { get; set; }
        public SchoolManager? SchoolManager { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation
        public ICollection<Class> Classes { get; set; } = new List<Class>();
        public ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
