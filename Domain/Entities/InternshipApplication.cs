using Domain.Common;
using Domain.Enums;
namespace Domain.Entities
{
    public class InternshipApplication : BaseEntity
    {
        public int StudentId { get; set; }
        public int InternshipId { get; set; }
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;

        public Student Student { get; set; } = null!;
        public Internship Internship { get; set; } = null!;
    }
}