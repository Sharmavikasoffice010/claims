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
    public class PatientInfoConfiguration : IEntityTypeConfiguration<PatientInfo>
    {
        public void Configure(EntityTypeBuilder<PatientInfo> pi)
        {
            pi.ToTable("Patients");
            pi.HasKey(x => x.Id);
            pi.Property(x => x.FirstName).HasMaxLength(1000).IsRequired();
            pi.Property(x => x.LastName).HasMaxLength(1000).IsRequired();
            pi.Property(x => x.MemberId).HasMaxLength(5000).IsRequired();
            pi.Property(x => x.Gender).HasMaxLength(100);
            pi.Property(x => x.ComorbidityStatus).HasMaxLength(100);

            pi.HasOne(p => p.Address)
              .WithMany()
              .HasForeignKey(p => p.AddressId)
              .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
