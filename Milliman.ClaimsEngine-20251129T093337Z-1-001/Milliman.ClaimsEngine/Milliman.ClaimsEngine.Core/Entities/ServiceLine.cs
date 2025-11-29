using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Core.Entities
{
    public class ServiceLine
    {
        [Key]
        public Guid Id { get; set; } // Primary key (new Guid)

        public Guid ClaimId { get; set; } // Foreign key
        [ForeignKey("ClaimId")]
        public Claim Claim { get; set; }

        [Required, MaxLength(200)]
        public string ServiceCode { get; set; } // e.g., CPT/HCPCS

        [MaxLength(200)]
        public string ProcedureCode { get; set; } // e.g., ICD-10-PCS

        public DateTime ServiceDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ChargeAmount { get; set; }

        public int Quantity { get; set; }

        [MaxLength(250)]
        public string Modifiers { get; set; } // Comma-separated

        public List<ServiceLineDiagnosisPointer> DiagnosisPointers { get; set; } // // Indices linking to claim-level DiagnosisCodes (1-based)

        public string LineId { get; set; }                 // Unique line identifier
        public DateTime? ServiceFromDate { get; set; }
        public DateTime? ServiceToDate { get; set; }
        public string ProcedureDescription { get; set; }
        public string DiagnosisCode { get; set; }          // ICD-10
        public string DiagnosisDescription { get; set; }
        public decimal? BilledAmount { get; set; }
        public decimal? AllowedAmount { get; set; }
        public decimal? PaidAmount { get; set; }
        public int? Units { get; set; }
        public string Modifier { get; set; }
        public string PlaceOfService { get; set; }
        public string RenderingProviderId { get; set; }
        public string BillingProviderId { get; set; }
        public string FacilityId { get; set; }
        public string? AdmissionType { get; set; }          // e.g., Elective, Emergency
        public DateTime? DischargeDate { get; set; }
        public string ClaimLineStatus { get; set; }        // e.g., Processed, Rejected, Pending
    }
}
