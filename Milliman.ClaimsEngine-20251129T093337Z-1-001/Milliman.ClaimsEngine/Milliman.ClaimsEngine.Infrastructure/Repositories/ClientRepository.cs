using Microsoft.EntityFrameworkCore;
using Milliman.ClaimsEngine.Core.Entities;
using Milliman.ClaimsEngine.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly ClaimsDbContext _db;
        public ClientRepository(ClaimsDbContext db) { _db = db; }

        public async Task AddAsync(Client client, CancellationToken ct = default)
        {
            if (client == null) throw new ArgumentNullException(nameof(client));
            client.CreatedAt = DateTime.UtcNow;
            await _db.Clients.AddAsync(client, ct);
            await _db.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var entity = await _db.Clients.FirstOrDefaultAsync(c => c.Id == id, ct);
            if (entity == null) return;
            _db.Clients.Remove(entity);
            await _db.SaveChangesAsync(ct);
        }


        public async Task<bool> ExistsByClientIdAsync(string clientId, CancellationToken ct = default)
        {
            // Example implementation using Entity Framework  
            return await _db.Clients.AnyAsync(c => c.ClientId == clientId, ct);
        }

        public async Task<Client?> GetByClientIdAsync(string clientId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(clientId)) return null;
            return await _db.Clients
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.ClientId == clientId, ct);
        }
        public async Task<Client?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await _db.Clients
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id, ct);
        }

        public async Task<(IReadOnlyList<Client> Items, long Total)> GetPagedAsync(int page, int pageSize, string? filter, CancellationToken ct = default)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 20;

            IQueryable<Client> q = _db.Clients.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter))
            {
                var f = filter.Trim().ToLowerInvariant();
                q = q.Where(c => c.ClientId.ToLower().Contains(f) || c.DisplayName.ToLower().Contains(f) || (c.ContactEmail != null && c.ContactEmail.ToLower().Contains(f)));
            }

            var total = await q.LongCountAsync(ct);
            var items = await q
                .OrderBy(c => c.DisplayName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, total);
        }

        public async Task<string?> GetPolicyJsonAsync(Guid clientId, CancellationToken ct = default)
        {
            var client = await _db.Clients
                .AsNoTracking()
                .Where(c => c.Id == clientId)
                .Select(c => new { c.PolicyJson })
                .FirstOrDefaultAsync(ct);

            return client?.PolicyJson;
        }

        public async Task SetPolicyJsonAsync(Guid clientId, string policyJson, CancellationToken ct = default)
        {
            var client = await _db.Clients.FirstOrDefaultAsync(c => c.Id == clientId, ct);
            if (client == null) throw new InvalidOperationException($"Client {clientId} not found.");
            client.PolicyJson = policyJson;
            client.UpdatedAt = DateTime.UtcNow;
            _db.Clients.Update(client);
            await _db.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(Client client, CancellationToken ct = default)
        {
            if (client == null) throw new ArgumentNullException(nameof(client));
            client.UpdatedAt = DateTime.UtcNow;
            _db.Clients.Update(client);
            await _db.SaveChangesAsync(ct);
        }

    }
}
