using Microsoft.EntityFrameworkCore;
using Milliman.ClaimsEngine.Core.Entities;
using Milliman.ClaimsEngine.Core.Entities.ClaimsRef;
using Milliman.ClaimsEngine.Core.Entities.Terrif;
using Milliman.ClaimsEngine.Infrastructure.Persistence.Configurations;
using System.Reflection.Emit;

namespace Milliman.ClaimsEngine.Infrastructure.Persistence
{
    public class ClaimsDbContext : DbContext
    {
        public ClaimsDbContext(DbContextOptions<ClaimsDbContext> opts) : base(opts) { }

        // ------------- Existing DBSets (DON'T TOUCH) -----------------

        public DbSet<AdjudicationResult> AdjudicationResults => Set<AdjudicationResult>();
        public DbSet<Client> Clients => Set<Client>();

        public DbSet<Claim> Claims { get; set; }
        public DbSet<PatientInfo> Patients { get; set; }
        public DbSet<ProviderInfoEntity> Providers { get; set; }
        public DbSet<PayerInfo> Payers { get; set; }
        public DbSet<ServiceLine> ServiceLines { get; set; }
        public DbSet<ClaimDiagnosisCode> ClaimDiagnosisCodes { get; set; }
        public DbSet<ClaimProcedureCode> ClaimProcedureCodes { get; set; }
        public DbSet<ServiceLineDiagnosisPointer> ServiceLineDiagnosisPointers { get; set; }
        public DbSet<AddressEntity> Addresses { get; set; }
        public DbSet<AccidentDetails> AccidentDetails { get; set; }

        public DbSet<MemberEntity> Members { get; set; }

        #region Tarrif DBSets
        public DbSet<TariffCategory> TariffCategories { get; set; } = null!;
        public DbSet<TariffMaster> TariffMasters { get; set; } = null!;
        public DbSet<TariffRate> TariffRates { get; set; } = null!;
        public DbSet<ProviderTariffOverride> TariffOverrides { get; set; } = null!;
        #endregion

        #region ClaimsRef
        public DbSet<Category> Categories { get; set; }
        public DbSet<RuleListMaster> RuleListMasters { get; set; } = null!;
        #endregion


        // *****************************************************************
        // ⭐⭐ 
        // *****************************************************************
        public DbSet<NcciRuleEntity> NcciRules { get; set; }
        // *****************************************************************


        public DbSet<ProcedureMaster> ProcedureMaster { get; set; }
        public DbSet<DiagnosisMaster> DiagnosisMaster { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(ClaimsDbContext).Assembly);
            TariffConfiguration.Configure(builder);

            // ------------------ ClaimProcedureCode Mapping (Existing) ------------------
            builder.Entity<ClaimProcedureCode>(p =>
            {
                p.ToTable("ClaimProcedureCodes");
                p.HasKey(x => x.Id);
                p.Property(x => x.ProcedureCode).HasMaxLength(20).IsRequired();
            });

            // ------------------ Member Mapping (Existing) ------------------
            builder.Entity<MemberEntity>(e =>
            {
                e.ToTable("Members");
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.MemberId).IsUnique();
                e.Property(x => x.MemberName).HasMaxLength(200).IsRequired();
            });


            // *****************************************************************
            // ⭐⭐ NCCI TABLE MAPPING (ADDED SAFELY BELOW, NO CHANGE ANYWHERE ELSE)
            // *****************************************************************
            builder.Entity<NcciRuleEntity>(e =>
            {
                e.ToTable("NCCI_Table_Selected3"); // actual SQL table


                // RULE_ID
                e.HasKey(x => x.RuleId);
                e.Property(x => x.RuleId)
                    .HasColumnName("RULE_ID")
                    .HasMaxLength(100);

                // RULE_ID Index (Duplicate safe mode)
                e.HasIndex(x => x.RuleId)
                    .IsUnique(false);     // Make true if DB has no duplicates

                // RULE_TYPE
                e.Property(x => x.RuleType)
                    .HasColumnName("RULE_TYPE")
                    .HasMaxLength(50);

                // PRIMARY_MED_CODE
                e.Property(x => x.PrimaryMedCode)
                    .HasColumnName("PRIMARY_MED_CODE")
                    .HasMaxLength(50);

                e.Property(x => x.PrimaryMedCodeDescription)
                    .HasColumnName("PRIMARY_MED_CODE_DESCRIPTION")
                    .HasMaxLength(500);

                // SECONDARY MED CODE
                e.Property(x => x.SecondaryMedCode)
                    .HasColumnName("SECONDARY_MED_CODE")
                    .HasMaxLength(50);

                e.Property(x => x.SecondaryMedCodeDescription)
                    .HasColumnName("SECONDARY_MED_CODE_DESCRIPTION")
                    .HasMaxLength(500);

                // MODIFIRE
                e.Property(x => x.Modifire)
                    .HasColumnName("MODIFIRE")
                    .HasMaxLength(50);

                e.Property(x => x.ModifireDescription)
                    .HasColumnName("MODIFIRE_DESCRIPTION")
                    .HasMaxLength(500);

                // RATIONALE
                e.Property(x => x.PtpEditRationale)
                    .HasColumnName("PTP_EDIT_RATIONALE")
                    .HasMaxLength(1000);
            });
            // *****************************************************************
            // ⭐⭐ END OF NCCI MAPPING
            // *****************************************************************


            // 
            // (All your commented blocks and old mapping remains untouched)

            // ------------------ RuleList_Master Mapping ------------------
            builder.Entity<RuleListMaster>(e =>
            {
                e.ToTable("RuleList_Master");

               
                e.HasKey(x => x.Rule_Code);

                e.Property(x => x.Rule_Code)
                    .HasColumnName("Rule_Code")
                    .HasMaxLength(50)
                    .IsRequired();

                e.Property(x => x.CategoryCode)
                    .HasColumnName("CategoryCode")
                    .HasMaxLength(50)
                    .IsRequired();

                e.Property(x => x.Description)
                    .HasColumnName("Description")
                    .HasMaxLength(255);

                e.Property(x => x.CreatedOn)
                    .HasColumnName("CreatedOn");

                e.Property(x => x.UpdatedOn)
                    .HasColumnName("UpdatedOn");

                e.Property(x => x.CreatedBy)
                    .HasColumnName("CreatedBy")
                    .HasMaxLength(200);

                e.Property(x => x.IsActive)
                    .HasColumnName("IsActive");
            });


            builder.Entity<ProcedureMaster>(e =>
            {
                e.ToTable("ProcedureMaster");
                e.HasKey(x => x.ProcedureId);
            });

            builder.Entity<DiagnosisMaster>(e =>
            {
                e.ToTable("Diagnosis_Master");
                e.HasKey(x => x.DiagnosisId);
            });
        }
    }
}
