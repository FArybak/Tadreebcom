using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{

    public class InternshipApplicationConfiguration : IEntityTypeConfiguration<InternshipApplication>
    {
        public void Configure(EntityTypeBuilder<InternshipApplication> builder)
        {
            builder.ToTable("applications");

            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id).HasColumnName("application_id");

            // The documentation calls this column apply_date
            builder.Property(a => a.CreatedAtUtc).HasColumnName("apply_date");

            builder.Property(a => a.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasDefaultValue(ApplicationStatus.Pending);

            builder.HasOne(a => a.Student)
                .WithMany(s => s.Applications)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Internship)
                .WithMany(i => i.Applications)
                .HasForeignKey(a => a.InternshipId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(a => new { a.StudentId, a.InternshipId }).IsUnique();
        }
    }
}