using Milliman.ClaimsEngine.Core.Entities.Terrif;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs.TariffDTO
{
    public class TariffRateDTO
    {
        public int Id { get; set; }
        public decimal Rate { get; set; }
        public string Currency { get; set; } = null!;
        public DateTime EffectiveFrom { get; set; } = DateTime.Now;
        public DateTime? EffectiveTo { get; set; } = null;
        public ProviderTariffOverrideDTO? ProviderTariffOverrideDTO { get; set; }
    }
}
