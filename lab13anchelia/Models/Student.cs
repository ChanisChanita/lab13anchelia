using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace lab13anchelia.Models
{
    public class Student
    {
        [Key]
        public int IdStudent { get; set; }

        [ForeignKey("Grade")]
        public int GradeId { get; set; }

        [Required]
        [MaxLength(45)]
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string? Email { get; set; }

        public Grade? Grade { get; set; }

        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}