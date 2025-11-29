using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Core.Entities
{
    public class PayerInfo
    {
        [Key]
        public Guid Id { get; set; } // Primary key (new Guid)

        [Required, MaxLength(50)]
        public string PayerIdExternal { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; }
    }
}
