using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Student> Students { get; }
        DbSet<TrainingProvider> TrainingProviders { get; }
        DbSet<Internship> Internships { get; }
        DbSet<InternshipApplication> Applications { get; }
        DbSet<SavedInternship> SavedInternships { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
