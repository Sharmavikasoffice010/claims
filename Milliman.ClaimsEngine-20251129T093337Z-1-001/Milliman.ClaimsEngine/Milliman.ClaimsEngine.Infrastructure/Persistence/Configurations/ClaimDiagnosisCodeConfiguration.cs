using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Milliman.ClaimsEngine.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Persistence.Configurations
{
    public class ClaimDiagnosisCodeConfiguration : IEntityTypeConfiguration<ClaimDiagnosisCode>
    {
        public void Configure(EntityTypeBuilder<ClaimDiagnosisCode> d)
        {
            d.ToTable("ClaimDiagnosisCodes");
            d.HasKey(x => x.Id);
            d.Property(x => x.DiagnosisCode).HasMaxLength(20).IsRequired();
            d.Property(x => x.Sequence).IsRequired();
        }
    }
}
