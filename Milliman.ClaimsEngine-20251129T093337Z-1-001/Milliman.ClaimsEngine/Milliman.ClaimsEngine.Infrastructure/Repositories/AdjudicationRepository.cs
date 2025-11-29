using Milliman.ClaimsEngine.Core.Entities;
using Milliman.ClaimsEngine.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories
{
    public class AdjudicationRepository
    {
        private readonly ClaimsDbContext _db;
        public AdjudicationRepository(ClaimsDbContext db) { _db = db; }
        public async Task AddResultAsync(AdjudicationResult r) { await _db.AdjudicationResults.AddAsync(r); await _db.SaveChangesAsync(); }
    }
}
