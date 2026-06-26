namespace lab13anchelia.Responses
{
    public class StudentResponse
    {
        public int IdStudent { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string? Email { get; set; }

        public string Grade { get; set; } = string.Empty;
    }
}