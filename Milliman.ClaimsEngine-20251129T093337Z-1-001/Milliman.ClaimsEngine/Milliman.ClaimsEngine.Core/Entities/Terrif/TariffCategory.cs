using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Core.Entities.Terrif
{
    public class TariffCategory
    {
        public int Id { get; set; } // Primary Key
        public string CategoryCode { get; set; } = null!;
        public string CategoryName { get; set; } = null!;
        // One category can have many masters
        public ICollection<TariffMaster> TariffMasters { get; set; } = new List<TariffMaster>();
    }
}
