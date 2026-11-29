using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{

    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.ToTable("students");

            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).HasColumnName("student_id");

            builder.Property(s => s.Username).IsRequired().HasMaxLength(100);
            builder.Property(s => s.FirstName).IsRequired().HasMaxLength(100);
            builder.Property(s => s.LastName).IsRequired().HasMaxLength(100);
            builder.Property(s => s.Email).IsRequired().HasMaxLength(191);
            builder.Property(s => s.PasswordHash).HasColumnName("password").IsRequired().HasMaxLength(255);
            builder.Property(s => s.PhoneNumber).HasMaxLength(30);
            builder.Property(s => s.University).HasMaxLength(255);
            builder.Property(s => s.Major).HasMaxLength(100);


            builder.HasIndex(s => s.Email).IsUnique();
            builder.HasIndex(s => s.Username).IsUnique();
        }
    }
}