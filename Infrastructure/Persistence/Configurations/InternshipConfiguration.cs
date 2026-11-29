using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{

    public class InternshipConfiguration : IEntityTypeConfiguration<Internship>
    {
        public void Configure(EntityTypeBuilder<Internship> builder)
        {
            builder.ToTable("internships");

            builder.HasKey(i => i.Id);
            builder.Property(i => i.Id).HasColumnName("internship_id");

            builder.Property(i => i.Title).IsRequired().HasMaxLength(255);
            builder.Property(i => i.TrainingNature).HasColumnType("nvarchar(max)");
            builder.Property(i => i.Location).HasMaxLength(100);
            builder.Property(i => i.WorkType).HasMaxLength(50);
            builder.Property(i => i.Category).HasMaxLength(255);
            builder.Property(i => i.TargetMajor).IsRequired().HasMaxLength(255);
            builder.Property(i => i.Slug).HasMaxLength(255);

            builder.Property(i => i.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasDefaultValue(InternshipStatus.Pending);

            builder.HasOne(i => i.Provider)
                .WithMany(p => p.Internships)
                .HasForeignKey(i => i.ProviderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(i => i.Status);
            builder.HasIndex(i => i.Slug);
            builder.Property(i => i.RowVersion).IsRowVersion();
            builder.Property(i => i.ApplicationDeadline).HasColumnType("date");
        }
    }
}