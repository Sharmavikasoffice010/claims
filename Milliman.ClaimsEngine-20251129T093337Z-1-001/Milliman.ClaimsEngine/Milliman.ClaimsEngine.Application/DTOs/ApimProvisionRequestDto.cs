using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs
{
    public class ApimProvisionRequestDto
    {
        [Required]
        public Guid ClientId { get; set; }

        // If true, force reprovision (recreate subscription / policy)
        public bool Force { get; set; } = false;
    }
}
