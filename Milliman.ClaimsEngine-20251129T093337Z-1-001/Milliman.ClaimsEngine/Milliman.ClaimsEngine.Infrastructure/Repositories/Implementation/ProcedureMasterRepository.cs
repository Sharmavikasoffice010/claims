using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Milliman.ClaimsEngine.Core.Entities.ClaimsRef;
using Milliman.ClaimsEngine.Infrastructure.Persistence;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories.Implementation
{
    public class ProcedureMasterRepository : IProcedureMasterRepository
    {
        private readonly ClaimsDbContext _db;
        private readonly ILogger<ProcedureMasterRepository> _logger;

        public ProcedureMasterRepository(ClaimsDbContext db, ILogger<ProcedureMasterRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        // ---------------- CREATE ----------------
        public async Task<ProcedureMaster> AddAsync(ProcedureMaster entity, CancellationToken ct = default)
        {
            // Check for duplicate primaryCode
            //if (await ExistsAsync(entity.PrimaryCode, ct))
            //    throw new ArgumentException($"PrimaryCode '{entity.PrimaryCode}' already exists.");

            await _db.ProcedureMaster.AddAsync(entity, ct);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        // ---------------- GET ALL ----------------
        public async Task<IEnumerable<ProcedureMaster>> GetAllAsync(CancellationToken ct = default)
        {
            return await _db.ProcedureMaster.AsNoTracking().ToListAsync(ct);
        }

        // ---------------- GET BY ID ----------------
        public async Task<ProcedureMaster?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _db.ProcedureMaster
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ProcedureId == id, ct);
        }

        // ---------------- CHECK DUPLICATE ----------------
        public async Task<bool> ExistsAsync(string primaryCode, CancellationToken ct = default)
        {
            return await _db.ProcedureMaster.AnyAsync(x => x.PrimaryCode == primaryCode, ct);
        }

        // ---------------- DELETE ----------------
        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var entity = await _db.ProcedureMaster.FirstOrDefaultAsync(x => x.ProcedureId == id, ct);
            if (entity == null) return false;

            _db.ProcedureMaster.Remove(entity);
            await _db.SaveChangesAsync(ct);
            return true;
        }

        // ---------------- UPDATE ----------------
        public async Task<ProcedureMaster?> UpdateAsync(ProcedureMaster entity, CancellationToken ct = default)
        {
            var existing = await _db.ProcedureMaster.FirstOrDefaultAsync(x => x.ProcedureId == entity.ProcedureId, ct);
            if (existing == null) return null;

            existing.PrimaryCode = entity.PrimaryCode;
            existing.Description = entity.Description;
            existing.Category = entity.Category;
            existing.GenderApplicable = entity.GenderApplicable;
            existing.MinAge = entity.MinAge;
            existing.MaxAge = entity.MaxAge;
            existing.IsActive = entity.IsActive;
            existing.UpdatedOn = DateTime.Now;

            await _db.SaveChangesAsync(ct);
            return existing;
        }
    }
}
