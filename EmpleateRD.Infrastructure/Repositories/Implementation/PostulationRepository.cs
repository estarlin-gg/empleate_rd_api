using EmpleateRD.Domain.Entities;
using EmpleateRD.Infrastructure.Data;
using EmpleateRD.Infrastructure.Repositories.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace EmpleateRD.Infrastructure.Repositories.Implementation
{
    public class PostulationRepository : IPostulationRepository
    {
        private readonly EmpleateContext _context;

        public PostulationRepository(EmpleateContext context)
        {
            _context = context;
        }

        public async Task CreatePostulation(Postulation postulation)
        {
            _context.Postulations.Add(postulation);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePostulation(Postulation postulation)
        {
            _context.Postulations.Update(postulation);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePostulation(Postulation postulation)
        {
            _context.Postulations.Remove(postulation);
            await _context.SaveChangesAsync();
        }

        public async Task<Postulation?> GetPostulationById(int id)
        {
            return await _context.Postulations
                .Include(p => p.Candidate)
                    .ThenInclude(c => c.User)
                .Include(p => p.Job)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Postulation>> GetAllPostulationByJob(int jobId)
        {
            return await _context.Postulations
                .Include(p => p.Candidate)
                    .ThenInclude(c => c.User)
                .Include(p => p.Job)
                .Where(p => p.JobId == jobId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Postulation>> GetAllPostulationByCandidate(string userId)
        {
            return await _context.Postulations
                .Include(p => p.Job)
                    .ThenInclude(j => j.Company)
                .Include(p => p.Candidate)
                .Where(p => p.Candidate.UserId == userId)
                .ToListAsync();
        }
    }
}
