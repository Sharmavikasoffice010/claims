using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Core.Entities.ClaimsRef
{
    [Table("RuleCategoryMaster")]
    public class Category
    {
        [Key]
        [Column("CategoryCode")]
        public required string CategoryCode { get; set; }
        [Column("CategoryName")]
        public required string CategoryName { get; set; }
        [Column("Description")]
        public required string Description { get; set; }
        [Column("CreatedOn")]
        public DateTime? CreatedOn { get; set; }=DateTime.UtcNow;
        [Column("UpdatedOn")]
        public DateTime? UpdatedOn { get; set; }= DateTime.UtcNow;
        public bool? IsActive { get; set; } = true;


    }
}
