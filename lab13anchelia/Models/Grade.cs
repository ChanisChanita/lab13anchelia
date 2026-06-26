using System.ComponentModel.DataAnnotations;

namespace lab13anchelia.Models
{
    public class Grade
    {
        [Key]
        public int IdGrade { get; set; }

        [Required]
        [MaxLength(45)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
        public bool Active { get; set; } = true;

        public ICollection<Student>? Students { get; set; }
    }
}