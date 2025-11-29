using Microsoft.EntityFrameworkCore;
using Milliman.ClaimsEngine.Core.Entities.Terrif;
using Milliman.ClaimsEngine.Infrastructure.Persistence;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Interface;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace Milliman.ClaimsEngine.Infrastructure.Repositories.Implementation
{
    public class TariffRepository : ITariffRepository
    {
        private readonly ClaimsDbContext _dbContext;

        public TariffRepository(ClaimsDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        //public async Task<TariffCategory> AddTariffAsync(TariffCategory category, CancellationToken cancellationToken = default)
        //{
        //    await _dbContext.TariffCategories.AddAsync(category, cancellationToken);
        //    await _dbContext.SaveChangesAsync(cancellationToken);
        //    return category;
        //}
        public async Task<TariffCategory> AddTariffAsync(TariffCategory category, CancellationToken cancellationToken = default)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category), "Tariff category cannot be null.");

            await _dbContext.TariffCategories.AddAsync(category, cancellationToken);

            // Handle TariffMasters and nested entities
            if (category.TariffMasters != null)
            {
                foreach (var master in category.TariffMasters)
                {
                    master.TariffCategoryId = category.Id; // Set FK
                    if (master.TariffRate != null)
                    {
                        master.TariffRate.TariffMasterId = master.Id; // Set FK
                        if (master.TariffRate.ProviderTariffOverride != null)
                        {
                            master.TariffRate.ProviderTariffOverride.TariffRateId = master.TariffRate.Id; // Set FK
                        }
                    }
                }
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return category;
        }

        public async Task<TariffCategory> UpdateTariffAsync(TariffCategory category, CancellationToken cancellationToken = default)
        {
            var existing = await GetTariffByIdAsync(category.Id, cancellationToken);
            if (existing == null)
            {
                throw new KeyNotFoundException($"TariffCategory with ID {category.Id} not found.");
            }

            
            existing.CategoryCode = category.CategoryCode;
            existing.CategoryName = category.CategoryName;

            // Update TariffMasters (remove old, add new)
            _dbContext.TariffMasters.RemoveRange(existing.TariffMasters);
            if (category.TariffMasters != null)
            {
                foreach (var master in category.TariffMasters)
                {
                    master.TariffCategory = existing; 
                    _dbContext.TariffMasters.Add(master);
                }
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return existing;
        }

        public async Task DeleteTariffAsync(int id, CancellationToken cancellationToken = default)
        {
            var category = await GetTariffByIdAsync(id, cancellationToken);
            if (category == null)
            {
                throw new KeyNotFoundException($"TariffCategory with ID {id} not found.");
            }

            _dbContext.TariffCategories.Remove(category); // Cascade delete for children
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<TariffCategory?> GetTariffByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbContext.TariffCategories
                .Include(c => c.TariffMasters)
                .ThenInclude(m => m.TariffRate)
                .ThenInclude(r => r.ProviderTariffOverride)
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<TariffCategory>> GetAllTariffsAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.TariffCategories
                .Include(c => c.TariffMasters)
                    .ThenInclude(m => m.TariffRate)
                        .ThenInclude(r => r.ProviderTariffOverride)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
        public async Task<TariffMaster> AddTariffMasterAsync(int categoryId, TariffMaster master, CancellationToken cancellationToken = default)
        {
            var category = await _dbContext.TariffCategories.FindAsync(new object[] { categoryId }, cancellationToken);
            if (category == null)
                throw new KeyNotFoundException($"TariffCategory with ID {categoryId} not found.");

            master.TariffCategory = category;
            await _dbContext.TariffMasters.AddAsync(master, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return master;
        }

        public async Task DeleteTariffMasterAsync(int tariffMasterId, CancellationToken cancellationToken = default)
        {
            var master = await _dbContext.TariffMasters
                .Include(tm => tm.TariffRate)
                    .ThenInclude(tr => tr.ProviderTariffOverride)
                .FirstOrDefaultAsync(tm => tm.Id == tariffMasterId, cancellationToken);

            if (master == null)
                throw new KeyNotFoundException($"TariffMaster with ID {tariffMasterId} not found.");

            _dbContext.TariffMasters.Remove(master);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        //public async Task<TariffMaster> UpdateTariffMasterAsync(int tariffMasterId, TariffMaster master, CancellationToken cancellationToken = default)
        //{
        //    var existingMaster = await _dbContext.TariffMasters
        //        .Include(tm => tm.TariffRate)
        //            .ThenInclude(tr => tr.ProviderTariffOverride)
        //        .FirstOrDefaultAsync(tm => tm.Id == tariffMasterId, cancellationToken);

        //    if (existingMaster == null)
        //        throw new KeyNotFoundException($"TariffMaster with ID {tariffMasterId} not found.");

        //    // Update TariffMaster fields
        //    existingMaster.ProcedureCode = master.ProcedureCode;
        //    existingMaster.ProcedureDesc = master.ProcedureDesc;
        //    existingMaster.DefaultCurrency = master.DefaultCurrency;

        //    // Update or Create TariffRate
        //    if (existingMaster.TariffRate == null)
        //        existingMaster.TariffRate = new TariffRate();

        //    if (master.TariffRate != null)
        //    {
        //        existingMaster.TariffRate.Rate = master.TariffRate.Rate;
        //        existingMaster.TariffRate.Currency = master.TariffRate.Currency;
        //        existingMaster.TariffRate.EffectiveFrom = master.TariffRate.EffectiveFrom;
        //        existingMaster.TariffRate.EffectiveTo = master.TariffRate.EffectiveTo;

        //        // Update or Create ProviderTariffOverride
        //        if (existingMaster.TariffRate.ProviderTariffOverride == null)
        //            existingMaster.TariffRate.ProviderTariffOverride = new ProviderTariffOverride();

        //        if (master.TariffRate.ProviderTariffOverride != null)
        //        {
        //            var overrideData = master.TariffRate.ProviderTariffOverride;
        //            existingMaster.TariffRate.ProviderTariffOverride.OverriddenRate = overrideData.OverriddenRate;
        //            existingMaster.TariffRate.ProviderTariffOverride.Currency = overrideData.Currency;
        //            existingMaster.TariffRate.ProviderTariffOverride.PatientType = overrideData.PatientType;
        //            existingMaster.TariffRate.ProviderTariffOverride.LocationCode = overrideData.LocationCode;
        //            existingMaster.TariffRate.ProviderTariffOverride.EffectiveFrom = overrideData.EffectiveFrom;
        //            existingMaster.TariffRate.ProviderTariffOverride.EffectiveTo = overrideData.EffectiveTo;
        //        }
        //    }

        //    await _dbContext.SaveChangesAsync(cancellationToken);
        //    return existingMaster;
        //}
        public async Task<TariffMaster> UpdateTariffMasterAsync(int tariffMasterId, TariffMaster master, CancellationToken cancellationToken = default)
        {
            var existingMaster = await _dbContext.TariffMasters
                .Include(tm => tm.TariffRate)
                    .ThenInclude(tr => tr.ProviderTariffOverride)
                .FirstOrDefaultAsync(tm => tm.Id == tariffMasterId, cancellationToken);

            if (existingMaster == null)
                throw new KeyNotFoundException($"TariffMaster with ID {tariffMasterId} not found.");

            // Update basic fields
            existingMaster.ProcedureCode = master.ProcedureCode;
            existingMaster.ProcedureDesc = master.ProcedureDesc;
            existingMaster.DefaultCurrency = master.DefaultCurrency;

            // Update TariffRate
            if (master.TariffRate != null)
            {
                if (existingMaster.TariffRate == null)
                    existingMaster.TariffRate = new TariffRate();

                existingMaster.TariffRate.Rate = master.TariffRate.Rate;
                existingMaster.TariffRate.Currency = master.TariffRate.Currency;
                existingMaster.TariffRate.EffectiveFrom = master.TariffRate.EffectiveFrom;
                existingMaster.TariffRate.EffectiveTo = master.TariffRate.EffectiveTo;

                // === Override: Sirf tab update karo jab user bhejega ===
                if (master.TariffRate.ProviderTariffOverride != null)
                {
                    if (existingMaster.TariffRate.ProviderTariffOverride == null)
                        existingMaster.TariffRate.ProviderTariffOverride = new ProviderTariffOverride();

                    var ovr = master.TariffRate.ProviderTariffOverride;
                    existingMaster.TariffRate.ProviderTariffOverride.OverriddenRate = ovr.OverriddenRate;
                    existingMaster.TariffRate.ProviderTariffOverride.Currency = ovr.Currency;
                    existingMaster.TariffRate.ProviderTariffOverride.PatientType = ovr.PatientType;
                    existingMaster.TariffRate.ProviderTariffOverride.LocationCode = ovr.LocationCode;
                    existingMaster.TariffRate.ProviderTariffOverride.EffectiveFrom = ovr.EffectiveFrom;
                    existingMaster.TariffRate.ProviderTariffOverride.EffectiveTo = ovr.EffectiveTo;
                }
                // Agar override nahi bheja → purana override safe rahega!
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return existingMaster;
        }

    }
}