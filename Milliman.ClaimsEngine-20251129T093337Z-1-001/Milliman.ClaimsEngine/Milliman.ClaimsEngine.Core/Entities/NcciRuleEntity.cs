// Milliman.ClaimsEngine.Core.Entities/NcciRuleEntity.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Milliman.ClaimsEngine.Core.Entities
{
    [Table("NCCI_Table_Selected3")] // exact table name (no trailing space)
    public class NcciRuleEntity
    {
        // RULE_ID is the PK (string)
        [Key]
        [Column("RULE_ID")]
        [MaxLength(100)]
        public string RuleId { get; set; } = string.Empty; // e.g. NCCI_HOSP_v80_2025_000211975

        [Column("RULE_TYPE")]
        [MaxLength(50)]
        public string RuleType { get; set; } = string.Empty;

        [Column("PRIMARY_MED_CODE")]
        [MaxLength(50)]
        public string PrimaryMedCode { get; set; } = string.Empty;

        [Column("PRIMARY_MED_CODE_DESCRIPTION")]
        [MaxLength(500)]
        public string PrimaryMedCodeDescription { get; set; } = string.Empty;

        [Column("SECONDARY_MED_CODE")]
        [MaxLength(50)]
        public string SecondaryMedCode { get; set; } = string.Empty;

        [Column("SECONDARY_MED_CODE_DESCRIPTION")]
        [MaxLength(500)]
        public string SecondaryMedCodeDescription { get; set; } = string.Empty;

        [Column("MODIFIRE")]
        [MaxLength(50)]
        public string Modifire { get; set; } = string.Empty;

        [Column("MODIFIRE_DESCRIPTION")]
        [MaxLength(500)]
        public string ModifireDescription { get; set; } = string.Empty;

        [Column("PTP_EDIT_RATIONALE")]
        [MaxLength(1000)]
        public string PtpEditRationale { get; set; } = string.Empty;
    }
}
