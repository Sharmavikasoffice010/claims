using AutoMapper;
using Microsoft.Extensions.Logging;
using Milliman.ClaimsEngine.Application.DTOs;
using Milliman.ClaimsEngine.Application.DTOs.ClaimsRefDTO;
using Milliman.ClaimsEngine.Application.Interfaces;
using Milliman.ClaimsEngine.Core.Entities.ClaimsRef;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Implementation;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.Services
{
    public class ClaimsRefService: IClaimsRefService
    {
        private readonly IClaimsRefRepository _claimsRefRepository;
        private readonly ILogger<ClaimsRefService> _logger;
        private readonly IMapper _mapper;

        public ClaimsRefService(IClaimsRefRepository claimsRefRepository,ILogger<ClaimsRefService> logger, IMapper mapper)
        {
            _claimsRefRepository = claimsRefRepository;
            _logger = logger;
            _mapper = mapper;
        }
        public async Task<Category> AddAsync(CategoryDTO dto, CancellationToken ct = default)
        {
            var entity = _mapper.Map<Category>(dto);

          
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);

            entity.CreatedOn = now;
            entity.UpdatedOn = null;

            return await _claimsRefRepository.AddAsync(entity, ct);
        }

        public async Task<bool> DeleteAsync(string categoryCode)
        {
            return await _claimsRefRepository.DeleteAsync(categoryCode);
        }
        public async Task<CategoryDTO?> GetByIdAsync(string categoryCode, CancellationToken ct = default)
        {
            var entity = await _claimsRefRepository.GetByIdAsync(categoryCode, ct);

            if (entity == null)
                return null;

            return _mapper.Map<CategoryDTO>(entity);
        }


        public async Task<bool> ExistsByCategoryCodeAsync(string categoryCode, CancellationToken ct = default)
        {
            return await _claimsRefRepository.ExistsByCategoryCodeAsync(categoryCode, ct);
        }

        public async Task<IEnumerable<CategoryDTO>> GetAllAsync(CancellationToken ct = default)
        {
            var list = await _claimsRefRepository.GetAllAsync(ct);

            try
            {
                return _mapper.Map<IEnumerable<CategoryDTO>>(list);
            }
            catch (Exception ex)
            {
                throw new Exception("Mapping failed while converting Category → CategoryDTO", ex);
            }
        }

        public async Task<Category> UpdateAsync(string categoryCode, CategoryDTO dto)
        {
            // Convert DTO → Entity
            var entity = _mapper.Map<Category>(dto);

            // Update repository
            var updatedEntity = await _claimsRefRepository.UpdateAsync(categoryCode, entity);

            return updatedEntity;
        }

    }
}
