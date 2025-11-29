using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Core.Entities.ClaimsRef
{
    [Table("ProcedureMaster")]
    public  class ProcedureMaster
    {
        [Key]
        public int ProcedureId { get; set; }

        public string PrimaryCode { get; set; }
        public string Description { get; set; } 
        public string? Category { get; set; }
        public string GenderApplicable { get; set; }   // Male / Female / Both
        public int MinAge { get; set; }
        public int MaxAge { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public DateTime? UpdatedOn { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
