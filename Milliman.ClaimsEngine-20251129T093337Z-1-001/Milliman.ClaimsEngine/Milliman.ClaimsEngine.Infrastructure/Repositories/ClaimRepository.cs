using Microsoft.EntityFrameworkCore;
using Milliman.ClaimsEngine.Core.Entities;

using Milliman.ClaimsEngine.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories
{
    public class ClaimRepository : IClaimRepository
    {
        private readonly ClaimsDbContext _db;

        public ClaimRepository(ClaimsDbContext db)
        {

            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public async Task ProcessClaimAsync(Claim claim, CancellationToken ct = default)
        {
            if (claim == null) throw new ArgumentNullException(nameof(claim));

            try
            {
                await _db.Claims.AddAsync(claim, ct);
                await _db.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                // Example: Log the exception
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw; // Rethrow the exception to maintain the stack trace
            }

            //using (var context = new ClaimsDbContext())
            //{
            //    using (var transaction = await context.Database.BeginTransactionAsync())
            //    {
            //        try
            //        {
            //            context.ClaimRequests.Add(claimRequest);  // Attach entire object graph

            //            await context.SaveChangesAsync();  // Saves all related entities in one go

            //            await transaction.CommitAsync();
            //        }
            //        catch
            //        {
            //            await transaction.RollbackAsync();
            //            throw;
            //        }
            //    }
            //}
        }
    }
    //public async Task<ClaimReques?> GetByClientAndReferenceAsync(string clientId, string claimReference) => await _db.Claims.FirstOrDefaultAsync(c => c.ClientId == clientId && c.ClaimReference == claimReference);
    //public async Task AddAsync(ClaimReques claim) { await _db.Claims.AddAsync(claim); await _db.SaveChangesAsync(); }
    //}
}
