using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs.ClaimRequest
{
    public class AccidentDetails
    {
        public DateTime? AccidentDate { get; set; }
        public string AccidentType { get; set; } // e.g., "Auto", "Work", "Other"
        public string Description { get; set; }
    }
}
