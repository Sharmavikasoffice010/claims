using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs.TariffDTO
{
    public class ProviderTariffOverrideDTO
    {
        public int Id { get; set; }
        public decimal OverriddenRate { get; set; }
        public string Currency { get; set; } = null!;
        public string? PatientType { get; set; }
        public string? LocationCode { get; set; }
        public DateTime EffectiveFrom { get; set; } = DateTime.Now;
        public DateTime? EffectiveTo { get; set; } = null;
    }
}
