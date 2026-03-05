using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmpleateRD.Domain.Entities;

namespace EmpleateRD.Infrastructure.Repositories.Abstraction
{
    public interface ICompanyRepository
    {

        Task CreateAsync(Company company);
        Task<Company?> GetByUserIdAsync(string userId);
        Task<Company?> GetByIdAsync(int id);
        Task<IEnumerable<Company>> GetAllAsync();
        Task UpdateAsync(Company company);

 
        Task<IEnumerable<Postulation>> GetPostulationsByJobAsync(int jobId);
        Task UpdatePostulationAsync(Postulation postulation);
    }
}
