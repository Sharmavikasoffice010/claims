using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs.ClaimsResponse
{
    public class FraudDetection
    {
        public double FraudScore { get; set; } // 0-1 scale, higher = more suspicious
        public bool IsFlagged { get; set; }
        public List<string> FraudReasons { get; set; } // e.g., "Inconsistent DRG for procedures"
    }
}
