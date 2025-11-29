using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Milliman.ClaimsEngine.Core.Entities;
using Milliman.ClaimsEngine.Core.Entities.Terrif;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Persistence.Configurations
{
    public class TariffConfiguration 
    {
        public static void Configure(ModelBuilder modelBuilder)
        {
            // ----------------------
            // TariffCategory
            // ----------------------
            var category = modelBuilder.Entity<TariffCategory>();
            category.ToTable("TariffCategory");
            category.HasKey(tc => tc.Id);
            category.Property(tc => tc.CategoryCode).IsRequired().HasMaxLength(150);
            category.Property(tc => tc.CategoryName).IsRequired().HasMaxLength(150);
            category.HasMany(tc => tc.TariffMasters)
                    .WithOne(tm => tm.TariffCategory)
                    .HasForeignKey(tm => tm.TariffCategoryId)
                    .OnDelete(DeleteBehavior.Cascade);

            // ----------------------
            // TariffMaster
            // ----------------------
            var master = modelBuilder.Entity<TariffMaster>();
            master.ToTable("TariffMaster");
            master.HasKey(tm => tm.Id);
            master.Property(tm => tm.ProcedureCode).IsRequired().HasMaxLength(150);
            master.Property(tm => tm.ProcedureDesc).IsRequired().HasMaxLength(200);
            master.Property(tm => tm.DefaultCurrency).IsRequired().HasMaxLength(100);

            master.HasOne(tm => tm.TariffRate)
                  .WithOne(tr => tr.TariffMaster)
                  .HasForeignKey<TariffRate>(tr => tr.TariffMasterId)
                  .OnDelete(DeleteBehavior.Cascade);

            // ----------------------
            // TariffRate
            // ----------------------
            var rate = modelBuilder.Entity<TariffRate>();
            rate.ToTable("TariffRate");
            rate.HasKey(tr => tr.Id);
            rate.Property(tr => tr.Rate).IsRequired();
            rate.Property(tr => tr.Currency).IsRequired().HasMaxLength(100);

            rate.HasOne(tr => tr.ProviderTariffOverride)
                .WithOne(p => p.TariffRate)
                .HasForeignKey<ProviderTariffOverride>(p => p.TariffRateId)
                .OnDelete(DeleteBehavior.Cascade);

            // ----------------------
            // ProviderTariffOverride
            // ----------------------
            var overrideEntity = modelBuilder.Entity<ProviderTariffOverride>();
            overrideEntity.ToTable("ProviderTariffOverride");
            overrideEntity.HasKey(p => p.Id);
            overrideEntity.Property(p => p.OverriddenRate).IsRequired();
            overrideEntity.Property(p => p.Currency).IsRequired().HasMaxLength(100);
            overrideEntity.Property(p => p.PatientType).HasMaxLength(150);
            overrideEntity.Property(p => p.LocationCode).HasMaxLength(150);


        }
    }
}
