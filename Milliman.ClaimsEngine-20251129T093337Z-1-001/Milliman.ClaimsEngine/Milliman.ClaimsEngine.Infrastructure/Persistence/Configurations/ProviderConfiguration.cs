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
    public class ProviderConfiguration : IEntityTypeConfiguration<ProviderInfoEntity>
    {
        public void Configure(EntityTypeBuilder<ProviderInfoEntity> pr)
        {

            pr.ToTable("Providers");

            // Primary Key
            pr.HasKey(x => x.Id);

            // Provider ID (External) - Unique & Required
            pr.Property(x => x.ProviderId)
                .HasMaxLength(50)
                .IsRequired()
                .HasColumnName("ProviderId");

            pr.HasIndex(x => x.ProviderId)
                .IsUnique();
            // Name - Required
            pr.Property(x => x.Name)
                .HasMaxLength(200)
                .IsRequired()
                .HasColumnName("Name");

            // NPI - Unique & Required
            pr.Property(x => x.NPI)
                .HasMaxLength(50)
                .IsRequired()
                .HasColumnName("NPI");

            pr.HasIndex(x => x.NPI)
                .IsUnique();

            // Specialty - Required
            pr.Property(x => x.Specialty)
                .HasMaxLength(100)
                .IsRequired()
                .HasColumnName("Specialty");

            // In-Network Flag - Required
            pr.Property(x => x.IsInNetwork)
                .IsRequired()
                .HasColumnName("IsInNetwork");

            // Credentialing Status - Required
            pr.Property(x => x.CredentialingStatus)
                .HasMaxLength(50)
                .IsRequired()
                .HasColumnName("CredentialingStatus");

            // Contact Number - Required
            pr.Property(x => x.ContactNumber)
                .HasMaxLength(20)
                .IsRequired()
                .HasColumnName("ContactNumber");

            // Email - Required & Unique
            pr.Property(x => x.Email)
                .HasMaxLength(100)
                .IsRequired()
                .HasColumnName("Email");

            pr.HasIndex(x => x.Email)
                .IsUnique();

           
            // Relationship: Provider → Address (One-to-One)
            pr.HasOne(p => p.Address)
                .WithMany()
                .HasForeignKey(p => p.AddressId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired(); // Address cannot be null

        }

    }
}
