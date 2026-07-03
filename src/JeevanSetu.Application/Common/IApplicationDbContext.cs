using System.Threading;
using System.Threading.Tasks;
using JeevanSetu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JeevanSetu.Application.Common
{
    public interface IApplicationDbContext
    {
        DbSet<Citizen> Citizens { get; }
        DbSet<CitizenAddress> CitizenAddresses { get; }
        DbSet<EmergencyContact> EmergencyContacts { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
