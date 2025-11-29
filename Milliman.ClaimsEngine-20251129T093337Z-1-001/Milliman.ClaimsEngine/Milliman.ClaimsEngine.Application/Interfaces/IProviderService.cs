
using Milliman.ClaimsEngine.Application.DTOs.ClaimRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.Interfaces
{
    public interface IProviderService
    {
        Task<ProviderInfo> AddProviderInfo(ProviderInfo providerInfo, CancellationToken ct = default);
        Task<ProviderInfo?> GetByIdAsync(string ProviderId, CancellationToken ct = default);
        Task<IEnumerable<ProviderInfo>> GetAllAsync(CancellationToken ct = default);
        Task<ProviderInfo> UpdateProviderAsync(ProviderInfo providerInfo, CancellationToken ct = default);
        Task DeleteProviderAsync(string ProviderId, CancellationToken ct = default);
    }
}
