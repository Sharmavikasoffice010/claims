using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Core.Entities.Terrif
{
    public class ProviderTariffOverride
    {
        public int Id { get; set; }
        [ForeignKey("TariffRateId")] // ← Changed: Now points to TariffRate
        public int TariffRateId { get; set; } // ← Changed: Property name to TariffRateId
        public TariffRate TariffRate { get; set; } // ← Relationship to TariffRate
        public decimal OverriddenRate { get; set; }
        public string Currency { get; set; } = null!;
        public string? PatientType { get; set; }
        public string? LocationCode { get; set; }
        public DateTime EffectiveFrom { get; set; } = DateTime.Now;
        public DateTime? EffectiveTo { get; set; }
    }
}