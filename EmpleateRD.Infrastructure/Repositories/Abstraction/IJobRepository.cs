using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmpleateRD.Domain.Entities;

namespace EmpleateRD.Infrastructure.Repositories.Abstraction
{
    public interface IJobRepository
    {
        Task CreateAsync(Job job);
        Task<Job?> GetByIdAsync(int id);
        Task<IEnumerable<Job>> GetAllAsync();
        Task<IEnumerable<Job>> GetByCompanyIdAsync(int companyId);
        Task UpdateAsync(Job job);
        Task DeleteAsync(Job job);
    }
}
