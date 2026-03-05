using EmpleateRD.Domain.Entities;
using EmpleateRD.Infrastructure.Data;
using EmpleateRD.Infrastructure.Repositories.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace EmpleateRD.Infrastructure.Repositories.Implementation
{
    public class CandidateRepository : ICandidateRepository
    {
        private readonly EmpleateContext _context;

        public CandidateRepository(EmpleateContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(Candidate candidate)
        {
            await _context.Candidates.AddAsync(candidate);
            await _context.SaveChangesAsync();
        }

        public async Task<Candidate?> GetByUserIdAsync(string userId)
        {
            return await _context.Candidates
                .Include(c => c.Applications)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<Candidate?> GetByIdAsync(int id)
        {
            return await _context.Candidates
                .Include(c => c.Applications)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Candidate>> GetAllAsync()
        {
            return await _context.Candidates.ToListAsync();
        }

        public async Task<IEnumerable<Postulation>> GetByJobAsync(int jobId)
        {
            return await _context.Postulations
                .Include(p => p.Candidate)
                .Where(p => p.JobId == jobId)
                .ToListAsync();
        }

        public async Task UpdateAsync(Candidate candidate)
        {
            candidate.UpdatedAt = DateTime.UtcNow;
            _context.Candidates.Update(candidate);
            await _context.SaveChangesAsync();
        }
    }
}
