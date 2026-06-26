using System.ComponentModel.DataAnnotations;

namespace lab13anchelia.Requests
{
    public class StudentRequest
    {
        public int GradeId { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string? Email { get; set; }
    }
}
