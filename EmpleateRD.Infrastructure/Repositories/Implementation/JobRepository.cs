using EmpleateRD.Domain.Entities;
using EmpleateRD.Infrastructure.Data;
using EmpleateRD.Infrastructure.Repositories.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace EmpleateRD.Infrastructure.Repositories.Implementation
{
    public class JobRepository : IJobRepository
    {
        private readonly EmpleateContext _context;

        public JobRepository(EmpleateContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(Job job)
        {
            _context.Jobs.Add(job);
            await _context.SaveChangesAsync();
        }

        public async Task<Job?> GetByIdAsync(int id)
        {
            return await _context.Jobs
                .Include(j => j.Company)
                .Include(j => j.Postulation)
                .FirstOrDefaultAsync(j => j.Id == id);
        }

        public async Task<IEnumerable<Job>> GetAllAsync()
        {
            return await _context.Jobs
                .Include(j => j.Company)
                .Include(j => j.Postulation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Job>> GetByCompanyIdAsync(int companyId)
        {
            return await _context.Jobs
                .Include(j => j.Company)
                .Include(j => j.Postulation)
                .Where(j => j.Company.Id == companyId)
                .ToListAsync();
        }

        public async Task UpdateAsync(Job job)
        {
            _context.Jobs.Update(job);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Job job)
        {
            _context.Jobs.Remove(job);
            await _context.SaveChangesAsync();
        }
    }
}
