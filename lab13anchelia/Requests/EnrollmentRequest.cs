using System.ComponentModel.DataAnnotations;

namespace lab13anchelia.Requests
{
    public class EnrollmentRequest
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public int CourseId { get; set; }
    }
}