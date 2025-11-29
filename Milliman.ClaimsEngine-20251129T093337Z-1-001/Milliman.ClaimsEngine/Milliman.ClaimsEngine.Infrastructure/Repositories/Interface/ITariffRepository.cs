using Milliman.ClaimsEngine.Core.Entities.Terrif;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories.Interface
{
    public interface ITariffRepository
    {
        Task<TariffCategory> AddTariffAsync(TariffCategory category, CancellationToken cancellationToken = default);
        Task<TariffCategory> UpdateTariffAsync(TariffCategory category, CancellationToken cancellationToken = default);
        Task DeleteTariffAsync(int id, CancellationToken cancellationToken = default);
        Task<TariffCategory?> GetTariffByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<TariffCategory>> GetAllTariffsAsync(CancellationToken cancellationToken = default);

        Task<TariffMaster> AddTariffMasterAsync(int categoryId, TariffMaster master, CancellationToken cancellationToken = default);
      
        Task DeleteTariffMasterAsync(int tariffMasterId, CancellationToken cancellationToken = default);

        Task<TariffMaster> UpdateTariffMasterAsync(int tariffMasterId, TariffMaster master, CancellationToken cancellationToken = default);
    }
}