using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs.ClaimRequest
{
    /// <summary>
    /// Prior authorization / authorization checks (Authorisation Checks sheet)
    /// </summary>
    public class AuthorizationInfo
    {
        public string AuthNumber { get; set; }             // Authorization number
        public string AuthType { get; set; }               // e.g., PriorAuth, PreCert
        public DateTime? AuthStartDate { get; set; }
        public DateTime? AuthEndDate { get; set; }
        public string AuthStatus { get; set; }             // e.g., Approved, Denied, Pending
        public bool? PriorAuthRequired { get; set; }
        public string AuthComments { get; set; }
    }
}
