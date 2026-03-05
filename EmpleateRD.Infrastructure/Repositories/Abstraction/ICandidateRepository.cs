using EmpleateRD.Domain.Entities;

namespace EmpleateRD.Infrastructure.Repositories.Abstraction
{
    public interface ICandidateRepository
    {
        Task CreateAsync(Candidate candidate);
        Task<Candidate?> GetByUserIdAsync(string userId);
        Task<Candidate?> GetByIdAsync(int id);
        Task<IEnumerable<Candidate>> GetAllAsync();
        Task<IEnumerable<Postulation>> GetByJobAsync(int jobId);
        Task UpdateAsync(Candidate candidate);
    }
}
