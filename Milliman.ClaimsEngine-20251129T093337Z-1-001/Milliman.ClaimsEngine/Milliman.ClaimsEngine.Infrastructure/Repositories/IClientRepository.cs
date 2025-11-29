using Milliman.ClaimsEngine.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories
{
    public interface IClientRepository
    {
        Task AddAsync(Client client, CancellationToken ct = default);
        Task<Client?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<Client?> GetByClientIdAsync(string clientId, CancellationToken ct = default);
        Task UpdateAsync(Client client, CancellationToken ct = default);
        Task DeleteAsync(Guid id, CancellationToken ct = default);

        // Paging & filtering
        Task<(IReadOnlyList<Client> Items, long Total)> GetPagedAsync(int page, int pageSize, string? filter, CancellationToken ct = default);

        // Policy helpers
        Task<string?> GetPolicyJsonAsync(Guid clientId, CancellationToken ct = default);
        Task SetPolicyJsonAsync(Guid clientId, string policyJson, CancellationToken ct = default);

        // Exists
        Task<bool> ExistsByClientIdAsync(string clientId, CancellationToken ct = default);
    }
}
