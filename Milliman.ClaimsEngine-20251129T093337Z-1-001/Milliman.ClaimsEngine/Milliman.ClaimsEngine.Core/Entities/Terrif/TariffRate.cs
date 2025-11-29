using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Core.Entities.Terrif
{
    public class TariffRate
    {
        public int Id { get; set; }
        public int TariffMasterId { get; set; } // FK
        public TariffMaster TariffMaster { get; set; }
        public decimal Rate { get; set; }
        public string Currency { get; set; } = null!;
        public DateTime EffectiveFrom { get; set; } = DateTime.Now;
        public DateTime? EffectiveTo { get; set; } = null;
        // One-to-one override
        public ProviderTariffOverride ProviderTariffOverride { get; set; } = null!;
    }
}
