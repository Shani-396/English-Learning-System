using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnglishLearningSystem.Models.Entities
{
    public class SchoolManager
    {
        [Key]
        public int SchoolManagerId { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation: כל בתי הספר שהמנהל הזה מנהל
        public ICollection<School> Schools { get; set; } = new List<School>();
    }
}
