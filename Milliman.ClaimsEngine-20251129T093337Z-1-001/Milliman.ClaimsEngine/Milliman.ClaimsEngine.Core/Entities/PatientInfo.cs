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
    public class PatientInfo
    {
        [Key]
        public Guid Id { get; set; } // Primary key (new Guid)

        [Required, MaxLength(100)]
        public string FirstName { get; set; }

        [Required, MaxLength(100)]
        public string LastName { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [Required, MaxLength(50)]
        public string MemberId { get; set; }

        [MaxLength(10)]
        public string Gender { get; set; } // e.g., "M", "F", "O"


        public Guid AddressId { get; set; } // Foreign key
        [ForeignKey("AddressId")]
        public AddressEntity Address { get; set; }

        [MaxLength(10)]
        public string ComorbidityStatus { get; set; } // e.g., "CC", "MCC"
    }
}
