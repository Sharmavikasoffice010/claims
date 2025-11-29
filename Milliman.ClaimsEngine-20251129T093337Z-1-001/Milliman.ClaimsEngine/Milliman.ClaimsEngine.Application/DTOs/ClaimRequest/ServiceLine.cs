using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs.ClaimRequest
{
    public class ServiceLine
    {
        public string ServiceCode { get; set; } // e.g., CPT/HCPCS code
        public List<int> DiagnosisPointers { get; set; } // Indices linking to claim-level DiagnosisCodes (1-based)
        public DateTime ServiceDate { get; set; }
        public decimal ChargeAmount { get; set; }
        public int Quantity { get; set; }

        public string LineId { get; set; }                 // Unique line identifier
        public DateTime? ServiceFromDate { get; set; }
        public DateTime? ServiceToDate { get; set; }
        public string ProcedureCode { get; set; }          // CPT/HCPCS/Local Code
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
        public string AdmissionType { get; set; }          // e.g., Elective, Emergency
        public DateTime? DischargeDate { get; set; }
        public string ClaimLineStatus { get; set; }        // e.g., Processed, Rejected, Pending
    }
}