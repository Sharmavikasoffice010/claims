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
    public class ServiceLineDiagnosisPointerConfiguration : IEntityTypeConfiguration<ServiceLineDiagnosisPointer>
    {
        public void Configure(EntityTypeBuilder<ServiceLineDiagnosisPointer> dp)
        {
            dp.ToTable("ServiceLineDiagnosisPointers");
            dp.HasKey(x => x.Id);

            dp.Property(x => x.PointerValue).IsRequired();

            dp.HasOne(d => d.ServiceLine)
              .WithMany(sl => sl.DiagnosisPointers)
              .HasForeignKey("ServiceLineId")
              .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
