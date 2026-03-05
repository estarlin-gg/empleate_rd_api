using EmpleateRD.Domain.Entities;
using EmpleateRD.Infrastructure.Data;
using EmpleateRD.Infrastructure.Repositories.Abstraction;
using Microsoft.EntityFrameworkCore;


namespace EmpleateRD.Infrastructure.Repositories.Implementation
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly EmpleateContext _context;

        public CompanyRepository(EmpleateContext context)
        {
            _context = context;
        }

        // =========================
        // CRUD Company
        // =========================
        public async Task CreateAsync(Company company)
        {
            _context.Companies.Add(company);
            await _context.SaveChangesAsync();
        }

        public async Task<Company?> GetByUserIdAsync(string userId)
        {
            return await _context.Companies
                .Include(c => c.Jobs)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<Company?> GetByIdAsync(int id)
        {
            return await _context.Companies
                .Include(c => c.Jobs)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Company>> GetAllAsync()
        {
            return await _context.Companies
                .Include(c => c.Jobs)
                .ToListAsync();
        }

        public async Task UpdateAsync(Company company)
        {
            _context.Companies.Update(company);
            await _context.SaveChangesAsync();
        }

        // =========================
        // POSTULACIONES
        // =========================
        public async Task<IEnumerable<Postulation>> GetPostulationsByJobAsync(int jobId)
        {
            return await _context.Postulations
                .Include(p => p.Candidate)
                .Include(p => p.Job)
                .Where(p => p.JobId == jobId)
                .ToListAsync();
        }

        public async Task UpdatePostulationAsync(Postulation postulation)
        {
            _context.Postulations.Update(postulation);
            await _context.SaveChangesAsync();
        }
    }
}
