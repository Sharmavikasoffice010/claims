using Milliman.ClaimsEngine.Application.DTOs.TariffDTO;
using System.Collections.Generic;
using System.Threading.Tasks;
using Milliman.ClaimsEngine.Application.DTOs.TariffDTO; // ← Add this
namespace Milliman.ClaimsEngine.Application.Interfaces
{
    public interface ITariffService
    {
        Task<TariffCategoryDTO> AddTariffAsync(TariffCategoryDTO tariffCategoryDTO, CancellationToken cancellationToken = default);
        Task<TariffCategoryDTO> UpdateTariffAsync(int id, TariffCategoryDTO tariffCategoryDTO, CancellationToken cancellationToken = default);
        Task DeleteTariffAsync(int id, CancellationToken cancellationToken = default);
        Task<TariffCategoryDTO> GetTariffByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<TariffCategoryDTO>> GetAllTariffsAsync(CancellationToken cancellationToken = default);
        Task<TariffMasterDTO> AddTariffMasterAsync(int categoryId, TariffMasterCreateDto dto, CancellationToken cancellationToken = default);

        Task DeleteTariffMasterAsync(int tariffMasterId, CancellationToken cancellationToken = default);
        Task<TariffMasterDTO> UpdateTariffMasterAsync(int tariffMasterId, TariffMasterUpdateDto dto, CancellationToken cancellationToken = default);


    }
}