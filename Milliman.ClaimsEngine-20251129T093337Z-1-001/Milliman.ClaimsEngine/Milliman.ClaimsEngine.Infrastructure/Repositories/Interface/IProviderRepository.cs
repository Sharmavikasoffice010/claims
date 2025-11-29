using Milliman.ClaimsEngine.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories.Interface
{
    public interface IProviderRepository
    {
        /// <summary>
        /// Find provider by external provider id (NPI or external system id).
        /// Returns null if not found.
        /// </summary>
        Task<ProviderInfoEntity?> GetByExternalIdAsync(string externalProviderId, CancellationToken ct = default);

        /// <summary>
        /// Add provider to DB (does not SaveChangesAsync here - implementer choice).
        /// Returns the added provider (with Id populated if persisted).
        /// </summary>
        Task<ProviderInfoEntity> AddAsync(ProviderInfoEntity provider, CancellationToken ct = default);
        Task<ProviderInfoEntity?> GetByIdAsync(string providExternalId, CancellationToken ct = default);
        Task<IEnumerable<ProviderInfoEntity>> GetAllAsync(CancellationToken ct = default);
        Task UpdateAsync(ProviderInfoEntity provider, CancellationToken ct = default);
        Task DeleteAsync(string providExternalId, CancellationToken ct = default);
    }
}
