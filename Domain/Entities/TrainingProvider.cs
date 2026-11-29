using Domain.Common;
using Domain.Enums;

namespace Domain.Entities
{
    public class TrainingProvider : BaseEntity
    {
        public string ProviderName { get; set; } = string.Empty;
        public string ProviderType { get; set; } = string.Empty;   // industry / sector
        public string? Location { get; set; }                      // city
        public string? Website { get; set; }
        public string ContactEmail { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string PasswordHash { get; set; } = string.Empty;
        public ProviderStatus Status { get; set; } = ProviderStatus.Pending;
        public string? Description { get; set; }

        public ICollection<Internship> Internships { get; set; } = [];
    }
}
