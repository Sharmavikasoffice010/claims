using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Milliman.ClaimsEngine.Core.Entities;
using Milliman.ClaimsEngine.Infrastructure.Persistence;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories.Implementation
{
    public class ProviderRepository : IProviderRepository
    {
        private readonly ClaimsDbContext _db;
        private readonly ILogger<ProviderRepository> _logger;

        public ProviderRepository(ClaimsDbContext db,ILogger<ProviderRepository> logger)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _logger = logger;
        }
        public async Task<ProviderInfoEntity> AddAsync(ProviderInfoEntity provider, CancellationToken ct = default)
        {
            // Check for duplicates
            bool exists = await _db.Providers.AnyAsync(p =>
                p.ProviderId == provider.ProviderId ||
                p.NPI == provider.NPI ||
                p.ContactNumber == provider.ContactNumber ||
                p.Email == provider.Email,
                ct // Pass cancellation token
            );

            if (exists)
            {
                throw new ArgumentException("A provider with the same ProviderId, NPI, Contact Number, or Email already exists.");
            }

            // Add provider
            await _db.Providers.AddAsync(provider, ct);

            // Save changes with cancellation token
            await _db.SaveChangesAsync(ct);

            return provider;
        }

        public async Task<ProviderInfoEntity?> GetByExternalIdAsync(string ProviderId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(ProviderId))
                throw new ArgumentException("External provider ID cannot be null or empty.", nameof(ProviderId));

            return await _db.Providers.FirstOrDefaultAsync(x => x.ProviderId == ProviderId, ct);
        }

        public async Task<ProviderInfoEntity?> GetByIdAsync(string ProviderId, CancellationToken ct = default)
        {
            return await _db.Providers
                    .Include(p => p.Address)                     // Include related Address
                    .FirstOrDefaultAsync(p => p.ProviderId == ProviderId, ct);

        }

        public async Task<IEnumerable<ProviderInfoEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await _db.Providers
                 .Include(p => p.Address)       // Include related Address
                 .AsNoTracking()
                 .ToListAsync(ct); 

        }
        public async Task UpdateAsync(ProviderInfoEntity provider, CancellationToken ct = default)
        {
            if (provider == null)
                throw new ArgumentNullException(nameof(provider), "Provider entity cannot be null.");

            try
            {
                // Load the existing provider from DB
                var existing = await _db.Providers
                    .Include(p => p.Address) // Include related address if needed
                    .FirstOrDefaultAsync(p => p.ProviderId == provider.ProviderId, ct);

                if (existing == null)
                {
                    throw new KeyNotFoundException($"Provider with ID '{provider.ProviderId}' not found.");
                }

                // Update the existing entity's fields
                existing.Name = provider.Name;
                existing.NPI = provider.NPI;
                existing.Email = provider.Email;
                existing.ContactNumber = provider.ContactNumber;
                existing.Specialty = provider.Specialty;
                existing.CredentialingStatus = provider.CredentialingStatus;
                existing.IsInNetwork = provider.IsInNetwork;

                if (provider.Address != null && existing.Address != null)
                {
                    existing.Address.Street = provider.Address.Street;
                    existing.Address.City = provider.Address.City;
                    existing.Address.State = provider.Address.State;
                    existing.Address.ZipCode = provider.Address.ZipCode;
                }

                await _db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database update failed for provider {@Provider}", provider);
                throw new ApplicationException("Failed to update provider due to database constraint.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error updating provider {@Provider}", provider);
                throw;
            }
        }


        public async Task DeleteAsync(string providerId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(providerId))
                throw new ArgumentException("ProviderId cannot be null or empty.", nameof(providerId));

            // Load provider (AddressId is enough)
            var provider = await _db.Providers
                .FirstOrDefaultAsync(p => p.ProviderId == providerId, ct);

            if (provider == null)
                throw new KeyNotFoundException($"Provider '{providerId}' not found.");

            // Store AddressId before deleting
            var addressId = provider.AddressId;

            // Delete Provider
            _db.Providers.Remove(provider);
            await _db.SaveChangesAsync(ct);

            // Check if Address is still used
            bool isAddressUsed = await _db.Providers.AnyAsync(p => p.AddressId == addressId, ct);
            if (!isAddressUsed)
            {
                var address = await _db.Addresses.FirstOrDefaultAsync(a => a.Id == addressId, ct);
                if (address != null)
                {
                    _db.Addresses.Remove(address);
                    await _db.SaveChangesAsync(ct);
                }
            }
        }

    }
}
