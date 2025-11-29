using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs.ClaimRequest
{
    /// <summary>
    /// Payment verification (Payment Verification sheet)
    /// </summary>
    public class PaymentInfo
    {
        public decimal? PaidAmount { get; set; }           // Actual payment issued by payer
        public decimal? NetPayableAmount { get; set; }
        public decimal? DeductibleAmount { get; set; }
        public decimal? CopayAmount { get; set; }
        public decimal? CoinsuranceAmount { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string PaymentReference { get; set; }       // Check number / Tran ID
        public string EOBCode { get; set; }                // Explanation of Benefits code
        public string PaymentMethod { get; set; }          // EFT, Cheque
        public string PaymentComments { get; set; }
    }
}
