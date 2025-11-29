using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Application.DTOs.ClaimsRefDTO
{
    
    public class CategoryDTO
    {
        public required string CategoryCode { get; set; }
        public required string CategoryName { get; set; }
        public required string Description { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool? IsActive { get; set; } = true;
    }
}
