using System.ComponentModel.DataAnnotations;

namespace lab13anchelia.Models
{
    public class Course
    {
        [Key]
        public int IdCourse { get; set; }

        [Required]
        [MaxLength(45)]
        public string Name { get; set; } = string.Empty;
        public int Credit { get; set; }

        public bool Active { get; set; } = true;

        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}