using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Core.Entities
{
    // ===============================================================
    // 📘 Claim Master Entity
    // ===============================================================
    // Represents a healthcare claim record, including identifiers,
    // patient and provider relationships, diagnosis/procedure codes,
    // financials, and extensible attributes.
    // ===============================================================

    public class Claim
    {
        // ---------------------------------------------------------------
        // 🔹 System & Source Metadata
        // ---------------------------------------------------------------

        public Guid Id { get; set; }                       // Primary key (internal system identifier)
        public string BusinessKey { get; set; }            // Source system's unique business key (external reference)
        public string SourceSystem { get; set; }           // Origin system, e.g., "HIS", "TPA", "ProviderPortal"
        public string SubmissionType { get; set; }         // Submission method, e.g., "Electronic", "Paper"
        public string Currency { get; set; }               // Claim currency (default usually "INR")

        // ---------------------------------------------------------------
        // 🔹 Claim Identification & Classification
        // ---------------------------------------------------------------

        [Required, MaxLength(50)]
        public string ExternalClaimID { get; set; } = null!;  // Unique external claim ID (from source system)

        [Required, MaxLength(50)]
        public string ClaimType { get; set; } = null!;        // e.g., "Inpatient", "Outpatient", "Professional"

        // ---------------------------------------------------------------
        // 🔹 Related Entities (One-to-One Relationships)
        // ---------------------------------------------------------------
        // Each of these may exist as a separate table linked by FK (optional)

        public PatientInfo? Patient { get; set; }             // Patient demographic & policy linkage
        public ProviderInfoEntity? Provider { get; set; }           // Primary submitting provider
        public ProviderInfoEntity? BillingProvider { get; set; }    // Entity responsible for billing
        public ProviderInfoEntity? ReferringProvider { get; set; }  // Referring or attending provider (if applicable)
        public PayerInfo? Payer { get; set; }                 // Payer or insurance company information

        // ---------------------------------------------------------------
        // 🔹 Clinical & Service Information
        // ---------------------------------------------------------------

        public List<ServiceLine> ServiceLines { get; set; } = new();             // Line-level service details
        public List<ClaimDiagnosisCode> DiagnosisCodes { get; set; } = new();    // ICD diagnosis codes (primary first)
        public List<ClaimProcedureCode> ProcedureCodes { get; set; } = new();    // CPT / ICD-10-PCS procedure codes

        [MaxLength(10)]
        public string? DRGCode { get; set; }                // DRG (Diagnosis Related Group) for inpatient claims

        [MaxLength(50)]
        public string? PriorAuthNumber { get; set; }        // Pre-authorization or approval number from payer

        public DateTime? DateOfAdmission { get; set; }      // Admission date for inpatient claims
        public DateTime? DateOfDischarge { get; set; }      // Discharge date for inpatient claims

        //public AccidentDetails? Accident { get; set; }    // Optional: Accident or injury details

        // ---------------------------------------------------------------
        // 🔹 Financial Information
        // ---------------------------------------------------------------

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalCharge { get; set; }            // Total billed charge

        public DateTime? SubmissionDate { get; set; }       // Date claim was submitted

        public decimal? ClaimedAmount { get; set; }         // Amount claimed by provider
        public decimal? AllowedAmount { get; set; }         // Amount allowed by payer after rules
        public decimal? NetPayableAmount { get; set; }        // Net payable amount after adjudication

        public string ClaimStatus { get; set; }             // Claim processing status: "Submitted", "Paid", etc.
        public string PaymentStatus { get; set; }           // Payment status: "Pending", "Paid", "Rejected"

        // ---------------------------------------------------------------
        // 🔹 Custom / Dynamic Attributes
        // ---------------------------------------------------------------
        // For storing additional non-schema data (JSON serialized)

        [Column(TypeName = "nvarchar(max)")]
        public string? CustomAttributesJson { get; set; }   // Raw JSON storage for extensible data

        [NotMapped]
        public Dictionary<string, object> CustomAttributes  // Deserialized view for easy use
        {
            get => !string.IsNullOrWhiteSpace(CustomAttributesJson)
                ? JsonSerializer.Deserialize<Dictionary<string, object>>(CustomAttributesJson) ?? new()
                : new();
            set => CustomAttributesJson = JsonSerializer.Serialize(value);
        }
    }

}
