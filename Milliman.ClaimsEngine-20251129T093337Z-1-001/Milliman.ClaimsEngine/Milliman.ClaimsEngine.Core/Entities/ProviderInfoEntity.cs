using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Core.Entities
{
    public class ProviderInfoEntity
    {
        [Key]
        public Guid Id { get; set; } // Primary key (new Guid)

        [Required, MaxLength(50)]
        public string ProviderId { get; set; } // NPI or internal ID

        [Required, MaxLength(200)]
        public string Name { get; set; }
              
        public string NPI { get; set; }                    // National Provider Identifier
       // public string ProviderName { get; set; }
        public string Specialty { get; set; }
        public bool? IsInNetwork { get; set; }
        public string CredentialingStatus { get; set; }    // e.g., Credentialed, Pending
        public string ContactNumber { get; set; }
        public string Email { get; set; }

        public Guid AddressId { get; set; } // Foreign key
        [ForeignKey("AddressId")]
        public AddressEntity Address { get; set; }
    }
}
