using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{

    public class TrainingProviderConfiguration : IEntityTypeConfiguration<TrainingProvider>
    {
        public void Configure(EntityTypeBuilder<TrainingProvider> builder)
        {
            builder.ToTable("training_providers");

            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id).HasColumnName("provider_id");

            builder.Property(p => p.ProviderName).IsRequired().HasMaxLength(255);
            builder.Property(p => p.ProviderType).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Location).HasMaxLength(100);
            builder.Property(p => p.Website).HasMaxLength(255);
            builder.Property(p => p.ContactEmail).IsRequired().HasMaxLength(191);
            builder.Property(p => p.PhoneNumber).HasMaxLength(30);
            builder.Property(p => p.PasswordHash).HasColumnName("password").IsRequired().HasMaxLength(255);
            builder.Property(p => p.Description).HasColumnType("nvarchar(max)");


            builder.Property(p => p.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasDefaultValue(ProviderStatus.Pending);

            builder.HasIndex(p => p.ContactEmail).IsUnique();
        }
    }
}