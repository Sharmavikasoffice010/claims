using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Core.Entities
{
    public class ServiceLineDiagnosisPointer
    {
        [Key]
        public Guid Id { get; set; } // Primary key (new Guid)

        public ServiceLine ServiceLine { get; set; }

        public int PointerValue { get; set; } // 1-based index referencing ClaimDiagnosisCode
    }
}
