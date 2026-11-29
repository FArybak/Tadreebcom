using Domain.Common;

namespace Domain.Entities
{
    public class SavedInternship : BaseEntity
    {
        public int StudentId { get; set; }
        public int InternshipId { get; set; }

        public Student Student { get; set; } = null!;
        public Internship Internship { get; set; } = null!;
    }
}
