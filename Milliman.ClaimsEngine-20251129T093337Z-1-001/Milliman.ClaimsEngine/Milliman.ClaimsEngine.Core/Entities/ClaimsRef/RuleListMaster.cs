using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Milliman.ClaimsEngine.Core.Entities.ClaimsRef
{
    [Table("RuleList_Master")]
    public class RuleListMaster
    {
        // Primary Key = Rule_Code
        [Key]
        [Column("Rule_Code")]
        [MaxLength(100)]
        public string Rule_Code { get; set; } = null!;

        [Column("CategoryCode")]
        [MaxLength(50)]
        public string CategoryCode { get; set; } = null!;

        [Column("Description")]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Column("CreatedOn")]
        public DateTime? CreatedOn { get; set; }

        [Column("UpdatedOn")]
        public DateTime? UpdatedOn { get; set; }

        [Column("CreatedBy")]
        [MaxLength(200)]
        public string? CreatedBy { get; set; }

        [Column("IsActive")]
        public bool IsActive { get; set; } = true;
    }
}
