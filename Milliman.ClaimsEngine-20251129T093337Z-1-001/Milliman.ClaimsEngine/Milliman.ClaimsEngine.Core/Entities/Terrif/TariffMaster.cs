using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Core.Entities.Terrif
{
    public class TariffMaster
    {
        public int Id { get; set; } // Primary Key
        public string ProcedureCode { get; set; } = null!;
        public string ProcedureDesc { get; set; } = null!;
        public string DefaultCurrency { get; set; } = null!;
        public int TariffCategoryId { get; set; } // FK to Category
                                                  // One-to-one with TariffRate
        public TariffCategory TariffCategory { get; set; } = null!; // <-- ADD THIS
        public TariffRate TariffRate { get; set; } = null!;
    }
}
