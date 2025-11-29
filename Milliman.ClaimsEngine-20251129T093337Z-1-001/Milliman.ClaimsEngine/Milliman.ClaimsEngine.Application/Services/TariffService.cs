using AutoMapper;
using Microsoft.Extensions.Logging;
using Milliman.ClaimsEngine.Application.DTOs.TariffDTO;
using Milliman.ClaimsEngine.Application.Interfaces;
using Milliman.ClaimsEngine.Core.Entities.Terrif;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace Milliman.ClaimsEngine.Application.Services
{
    public class TariffService : ITariffService
    {
        private readonly IMapper _mapper;
        private readonly ITariffRepository _tariffRepository;
        private readonly ILogger<TariffService> _logger;

        public TariffService(IMapper mapper, ITariffRepository tariffRepository, ILogger<TariffService> logger)
        {
            _mapper = mapper;
            _tariffRepository = tariffRepository;
            _logger = logger;
        }

        public async Task<TariffCategoryDTO> AddTariffAsync(TariffCategoryDTO tariffCategoryDTO, CancellationToken cancellationToken = default)
        {
            try
            {
                if (tariffCategoryDTO == null)
                    throw new ArgumentNullException(nameof(tariffCategoryDTO), "Tariff data cannot be null.");

                var tariffCategory = _mapper.Map<TariffCategory>(tariffCategoryDTO);
                if (tariffCategory == null || tariffCategory.TariffMasters == null)
                    throw new InvalidOperationException("Mapping failed: TariffCategory or TariffMasters is null. Check input JSON.");
                var addedEntity = await _tariffRepository.AddTariffAsync(tariffCategory, cancellationToken);
                return _mapper.Map<TariffCategoryDTO>(addedEntity); // Return with generated Id
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Duplicate tariff category detected");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding tariff info");
                throw new ApplicationException("An unexpected error occurred while adding tariff info.", ex);
            }
        }

        public async Task<TariffCategoryDTO> UpdateTariffAsync(int id, TariffCategoryDTO tariffCategoryDTO, CancellationToken cancellationToken = default)
        {
            try
            {
                if (tariffCategoryDTO == null)
                    throw new ArgumentNullException(nameof(tariffCategoryDTO), "Tariff data cannot be null.");

                var tariffCategory = _mapper.Map<TariffCategory>(tariffCategoryDTO);
                tariffCategory.Id = id; // Set ID from route
                var updatedEntity = await _tariffRepository.UpdateTariffAsync(tariffCategory, cancellationToken);
                return _mapper.Map<TariffCategoryDTO>(updatedEntity);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Tariff not found for update");
                throw;
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error during tariff update");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating tariff info");
                throw new ApplicationException("An unexpected error occurred while updating tariff info.", ex);
            }
        }

        public async Task DeleteTariffAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                await _tariffRepository.DeleteTariffAsync(id, cancellationToken);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Tariff not found for deletion");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting tariff info");
                throw new ApplicationException("An unexpected error occurred while deleting tariff info.", ex);
            }
        }

        public async Task<TariffCategoryDTO> GetTariffByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await _tariffRepository.GetTariffByIdAsync(id, cancellationToken);
            if (entity == null)
            {
                throw new KeyNotFoundException($"TariffCategory with ID {id} not found.");
            }
            return _mapper.Map<TariffCategoryDTO>(entity);
        }

        public async Task<IEnumerable<TariffCategoryDTO>> GetAllTariffsAsync(CancellationToken cancellationToken = default)
        {
            var entities = await _tariffRepository.GetAllTariffsAsync(cancellationToken);
            return _mapper.Map<IEnumerable<TariffCategoryDTO>>(entities);
        }

        public async Task<TariffMasterDTO> AddTariffMasterAsync(int categoryId, TariffMasterCreateDto dto, CancellationToken cancellationToken = default)
        {
            try
            {
                var master = _mapper.Map<TariffMaster>(dto);
                var addedEntity = await _tariffRepository.AddTariffMasterAsync(categoryId, master, cancellationToken);

                // YE LINE ADD KAR → ID DTO mein set karo
                var resultDto = _mapper.Map<TariffMasterDTO>(addedEntity);
                resultDto.Id = addedEntity.Id; // ← YE ZAROORI HAI

                return resultDto;
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Category not found");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding tariff master");
                throw new ApplicationException("An error occurred while adding tariff master.", ex);
            }
        }


        public async Task DeleteTariffMasterAsync(int tariffMasterId, CancellationToken cancellationToken = default)
        {
            try
            {
                await _tariffRepository.DeleteTariffMasterAsync(tariffMasterId, cancellationToken);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "TariffMaster not found for deletion");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting tariff master");
                throw new ApplicationException("An error occurred while deleting procedure.", ex);
            }
        }

        public async Task<TariffMasterDTO> UpdateTariffMasterAsync(int tariffMasterId, TariffMasterUpdateDto dto, CancellationToken cancellationToken = default)
        {
            try
            {
                var master = _mapper.Map<TariffMaster>(dto);
                var updatedEntity = await _tariffRepository.UpdateTariffMasterAsync(tariffMasterId, master, cancellationToken);
                return _mapper.Map<TariffMasterDTO>(updatedEntity);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "TariffMaster not found for update");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating tariff master");
                throw new ApplicationException("An error occurred while updating procedure.", ex);
            }
        }
    }
}