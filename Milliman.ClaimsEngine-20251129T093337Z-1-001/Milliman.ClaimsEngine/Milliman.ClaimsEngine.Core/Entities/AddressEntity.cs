using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Core.Entities
{
    public class AddressEntity
    {
        [Key]
        public Guid Id { get; set; } // Primary key (new Guid)

        [Required, MaxLength(2000)]
        public string Street { get; set; }

        [Required, MaxLength(1000)]
        public string City { get; set; }

        [Required, MaxLength(1000)]
        public string State { get; set; }

        [Required, MaxLength(200)]
        public string ZipCode { get; set; }
    }
}
