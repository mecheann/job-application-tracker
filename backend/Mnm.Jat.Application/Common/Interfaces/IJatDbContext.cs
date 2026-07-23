using Microsoft.EntityFrameworkCore;
using Mnm.Jat.Domain;

namespace Mnm.Jat.Application.Common.Interfaces
{
    public interface IJatDbContext
    {
        DbSet<User> Users { get; }
        DbSet<JobApplication> JobApplications { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
