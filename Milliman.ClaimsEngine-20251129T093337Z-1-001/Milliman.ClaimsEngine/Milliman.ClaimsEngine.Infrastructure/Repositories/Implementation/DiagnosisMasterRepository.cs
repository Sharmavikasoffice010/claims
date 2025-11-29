using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Milliman.ClaimsEngine.Core.Entities.ClaimsRef;
using Milliman.ClaimsEngine.Infrastructure.Persistence;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Interface;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories.Implementation
{
    public class DiagnosisMasterRepository : IDiagnosisMasterRepository
    {
        private readonly ClaimsDbContext _db;
        private readonly ILogger<DiagnosisMasterRepository> _logger;

        public DiagnosisMasterRepository(ClaimsDbContext db, ILogger<DiagnosisMasterRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        // ---------------- GET ALL ----------------
        public async Task<IEnumerable<DiagnosisMaster>> GetAllAsync(CancellationToken ct = default)
        {
            return await _db.DiagnosisMaster
                .AsNoTracking()
                .ToListAsync(ct);
        }

        // ---------------- GET BY ID ----------------
        public async Task<DiagnosisMaster?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _db.DiagnosisMaster
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.DiagnosisId == id, ct);
        }

        // ---------------- EXISTS (SecondaryCode) ----------------
        public async Task<bool> ExistsAsync(string secondaryCode, CancellationToken ct = default)
        {
            return await _db.DiagnosisMaster
                .AnyAsync(x => x.SecondaryCode == secondaryCode, ct);
        }

        // ---------------- CREATE ----------------
        public async Task<DiagnosisMaster> AddAsync(DiagnosisMaster entity, CancellationToken ct = default)
        {
            await _db.DiagnosisMaster.AddAsync(entity, ct);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        // ---------------- UPDATE ----------------
        public async Task<DiagnosisMaster?> UpdateAsync(DiagnosisMaster entity, CancellationToken ct = default)
        {
            var existing = await _db.DiagnosisMaster
                .FirstOrDefaultAsync(x => x.DiagnosisId == entity.DiagnosisId, ct);

            if (existing == null)
                return null;

            existing.SecondaryCode = entity.SecondaryCode;
            existing.Description = entity.Description;
            existing.BodyPart = entity.BodyPart;
            existing.SeverityLevel = entity.SeverityLevel;
            existing.IsActive = entity.IsActive;
            existing.UpdatedOn = DateTime.Now;

            await _db.SaveChangesAsync(ct);
            return existing;
        }

        // ---------------- DELETE ----------------
        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var entity = await _db.DiagnosisMaster
                .FirstOrDefaultAsync(x => x.DiagnosisId == id, ct);

            if (entity == null)
                return false;

            _db.DiagnosisMaster.Remove(entity);
            await _db.SaveChangesAsync(ct);
            return true;
        }
    }
}
