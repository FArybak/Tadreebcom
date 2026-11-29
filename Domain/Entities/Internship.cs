using Domain.Common;
using Domain.Enums;

namespace Domain.Entities
{
    public class Internship : BaseEntity
    {
        public int ProviderId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? TrainingNature { get; set; }
        public string? Location { get; set; }
        public string? WorkType { get; set; }                      // Remote / Hybrid / On-site
        public string? Category { get; set; }
        public string TargetMajor { get; set; } = string.Empty;
        public int MaxApplicants { get; set; }
        public InternshipStatus Status { get; set; } = InternshipStatus.Pending;
        public string? Slug { get; set; }
        public byte[] RowVersion { get; set; } = [];
        public DateOnly? ApplicationDeadline { get; set; }

        public TrainingProvider Provider { get; set; } = null!;
        public ICollection<InternshipApplication> Applications { get; set; } = [];
        public ICollection<SavedInternship> SavedByStudents { get; set; } = [];
    }
}
