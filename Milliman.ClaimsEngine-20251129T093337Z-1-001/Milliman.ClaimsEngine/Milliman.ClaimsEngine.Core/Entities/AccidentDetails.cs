using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Core.Entities
{
    public class AccidentDetails
    {
        [Key]
        public Guid Id { get; set; } // Primary key (new Guid)

        public DateTime? AccidentDate { get; set; }

        [MaxLength(50)]
        public string AccidentType { get; set; } // e.g., "Auto", "Work", "Other"

        [MaxLength(500)]
        public string Description { get; set; }
    }
}
