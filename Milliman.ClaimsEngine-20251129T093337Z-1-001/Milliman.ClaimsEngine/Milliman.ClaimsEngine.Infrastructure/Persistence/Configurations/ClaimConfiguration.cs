using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Milliman.ClaimsEngine.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Persistence.Configurations
{
    public class ClaimConfiguration : IEntityTypeConfiguration<Claim>
    {
        public void Configure(EntityTypeBuilder<Claim> e)
        {
            e.ToTable("Claims");
            e.HasKey(x => x.Id);

            e.Property(x => x.ExternalClaimID).HasMaxLength(50).IsRequired();
            e.Property(x => x.ClaimType).HasMaxLength(50).IsRequired();
            e.Property(x => x.TotalCharge).HasColumnType("decimal(18,2)");
            e.Property(x => x.AllowedAmount).HasColumnType("decimal(18,2)");
            e.Property(x => x.NetPayableAmount).HasColumnType("decimal(18,2)");

            e.HasMany(c => c.ServiceLines)
                .WithOne(sl => sl.Claim)
                .HasForeignKey(sl => sl.ClaimId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasMany(c => c.DiagnosisCodes)
                .WithOne(d => d.Claim)
                .HasForeignKey(d => d.ClaimId)
                .OnDelete(DeleteBehavior.Cascade);



            e.HasOne(c => c.Provider)
            .WithMany()
            .HasForeignKey("ProviderId")
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);


            e.HasOne(c => c.BillingProvider)
            .WithMany()
            .HasForeignKey("BillingProviderId")
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);


            e.HasOne(c => c.ReferringProvider)
            .WithMany()
            .HasForeignKey("ReferringProviderId")
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);


            e.HasOne(c => c.Patient)
            .WithMany()
            .HasForeignKey("PatientId")
            .IsRequired(true)
            .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
