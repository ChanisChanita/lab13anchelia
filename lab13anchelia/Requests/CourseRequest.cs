using System.ComponentModel.DataAnnotations;

namespace lab13anchelia.Requests
{
    public class CourseRequest
    {
        [Required]
        [MaxLength(45)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int Credit { get; set; }
    }
}