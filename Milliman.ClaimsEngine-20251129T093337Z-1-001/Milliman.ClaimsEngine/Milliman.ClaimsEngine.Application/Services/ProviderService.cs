using AutoMapper;
using Microsoft.Extensions.Logging;
using Milliman.ClaimsEngine.Application.DTOs.ClaimRequest;
using Milliman.ClaimsEngine.Application.Interfaces;
using Milliman.ClaimsEngine.Core.Entities;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.Services
{
    public class ProviderService : IProviderService
    {
        private readonly IMapper _mapper;
        private readonly IProviderRepository _repo;
        private readonly ILogger<ProviderService> _logger;

        public ProviderService(IMapper mapper, IProviderRepository repo, ILogger<ProviderService> logger)
        {
            _mapper = mapper;
            _repo = repo;
            _logger = logger;
        }


        public async Task<ProviderInfo> AddProviderInfo(ProviderInfo dto, CancellationToken ct = default)
        {
            try
            {// Map DTO to Entity
                var providerEntity = _mapper.Map<ProviderInfoEntity>(dto);

                // Add to repository
                var addedEntity = await _repo.AddAsync(providerEntity, ct);

                // Map Entity back to DTO and return
                return _mapper.Map<ProviderInfo>(addedEntity);
            }
            catch (ArgumentException) // Duplicate detected
            {
                throw; // Let controller handle it
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding provider info");
                throw new ApplicationException("An unexpected error occurred while adding provider info.", ex);
            }
        }

        public async Task<ProviderInfo?> GetByIdAsync(string ProviderId, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(ProviderId, ct);
            return entity == null ? null : _mapper.Map<ProviderInfo>(entity);
        }

        public async Task<IEnumerable<ProviderInfo>> GetAllAsync(CancellationToken ct = default)
        {
            var entities = await _repo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<ProviderInfo>>(entities);
        }

        public async Task<ProviderInfo> UpdateProviderAsync(ProviderInfo dto, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var entity = _mapper.Map<ProviderInfoEntity>(dto);
            await _repo.UpdateAsync(entity, ct);
            return _mapper.Map<ProviderInfo>(entity);

        }

        public async Task DeleteProviderAsync(string ProviderId, CancellationToken ct = default)
        {
            await _repo.DeleteAsync(ProviderId, ct);
        }


    }
}
