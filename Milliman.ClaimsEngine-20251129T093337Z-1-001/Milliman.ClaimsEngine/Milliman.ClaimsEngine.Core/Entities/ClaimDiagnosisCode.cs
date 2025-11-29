using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Core.Entities
{
    public class ClaimDiagnosisCode
    {
        [Key]
        public Guid Id { get; set; } // Primary key (new Guid)

        public Guid ClaimId { get; set; } // Foreign key
        [ForeignKey("ClaimId")]
        public Claim Claim { get; set; }

        [Required, MaxLength(20)]
        public string DiagnosisCode { get; set; } // e.g., "I10"

        public int Sequence { get; set; } // Order of diagnosis (1 = primary)
    }
}
