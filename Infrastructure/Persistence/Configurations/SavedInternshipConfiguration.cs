using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class SavedInternshipConfiguration : IEntityTypeConfiguration<SavedInternship>
    {
        public void Configure(EntityTypeBuilder<SavedInternship> builder)
        {
            builder.ToTable("saved_internships");

            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).HasColumnName("saved_internship_id");

            builder.HasOne(s => s.Student)
                .WithMany(st => st.SavedInternships)
                .HasForeignKey(s => s.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.Internship)
                .WithMany(i => i.SavedByStudents)
                .HasForeignKey(s => s.InternshipId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.HasIndex(s => new { s.StudentId, s.InternshipId }).IsUnique();
        }
    }
}