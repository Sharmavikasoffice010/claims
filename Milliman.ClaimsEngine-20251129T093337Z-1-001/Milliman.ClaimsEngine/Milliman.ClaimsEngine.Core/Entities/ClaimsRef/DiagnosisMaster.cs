using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Milliman.ClaimsEngine.Core.Entities.ClaimsRef
{
    [Table("Diagnosis_Master")]
    public class DiagnosisMaster
    {
        [Key]
        public int DiagnosisId { get; set; }

        public string SecondaryCode { get; set; }
        public string Description { get; set; }
        public string? BodyPart { get; set; }
        public string? SeverityLevel { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public DateTime? UpdatedOn { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
