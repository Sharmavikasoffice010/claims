using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Milliman.ClaimsEngine.Core.Entities;
using System.Security.Cryptography;

namespace Milliman.ClaimsEngine.Infrastructure.Persistence.Configurations
{
    public class ServiceLineConfiguration : IEntityTypeConfiguration<ServiceLine>
    {
        public void Configure(EntityTypeBuilder<ServiceLine> sl)
        {
            sl.ToTable("ServiceLines");
            sl.HasKey(x => x.Id);

            sl.Property(x => x.ServiceCode)
              .HasMaxLength(200)
              .IsRequired();

            sl.Property(x => x.ProcedureCode)
              .HasMaxLength(20);

            sl.Property(x => x.ChargeAmount)
              .HasColumnType("decimal(18,2)");

            sl.Property(x => x.Modifiers)
              .HasMaxLength(50);

            // relationships (Claim configured in ClaimConfiguration)
            sl.HasMany(s => s.DiagnosisPointers)
              .WithOne(dp => dp.ServiceLine)
              .HasForeignKey("ServiceLineId")
              .OnDelete(DeleteBehavior.Cascade);

           sl.Property(x => x.LineId).HasMaxLength(50);
            sl.Property(x => x.ProcedureDescription).HasMaxLength(500);
            sl.Property(x => x.DiagnosisCode).HasMaxLength(20);
            sl.Property(x => x.DiagnosisDescription).HasMaxLength(500);
            sl.Property(x => x.PlaceOfService).HasMaxLength(20);
            sl.Property(x => x.ClaimLineStatus).HasMaxLength(50);

            sl.Property(x => x.ServiceFromDate);
            sl.Property(x => x.ServiceToDate);
            sl.Property(x => x.BilledAmount);
            sl.Property(x => x.AllowedAmount);
            sl.Property(x => x.PaidAmount);
            sl.Property(x => x.Units);
            sl.Property(x => x.Modifier);
            sl.Property(x => x.RenderingProviderId);
            sl.Property(x => x.BillingProviderId);
            sl.Property(x => x.FacilityId);
            sl.Property(x => x.AdmissionType);
            sl.Property(x => x.DischargeDate);
            sl.Property(x => x.ClaimLineStatus);


        }
    }
}
