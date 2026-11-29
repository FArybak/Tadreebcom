using Domain.Common;

namespace Domain.Entities
{
    public class Student : BaseEntity
    {
        public string Username { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? University { get; set; }
        public string? Major { get; set; }

        public ICollection<InternshipApplication> Applications { get; set; } = [];
        public ICollection<SavedInternship> SavedInternships { get; set; } = [];
    }
}
