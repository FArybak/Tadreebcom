using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options), IApplicationDbContext
    {
        public DbSet<Student> Students => Set<Student>();
        public DbSet<TrainingProvider> TrainingProviders => Set<TrainingProvider>();
        public DbSet<Internship> Internships => Set<Internship>();
        public DbSet<InternshipApplication> Applications => Set<InternshipApplication>();
        public DbSet<SavedInternship> SavedInternships => Set<SavedInternship>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly); // This code scans the assembled code for all the clasess that have IEntityTypeConfiguration<T> implemented and applies the rules defined in those classes to the modelBuilder when converting the C# clasess to SQL tables.
        }
    }
}