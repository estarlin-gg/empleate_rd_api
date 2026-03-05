using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmpleateRD.Application.Dtos.Company;
using EmpleateRD.Domain.Entities;

namespace EmpleateRD.Application.Services.Abstraction
{
    public interface ICompanyService
    {
 
        Task CreateProfileAsync(CreateCompanyProfileDto dto, string userId);
        Task<CompanyProfileDto?> GetProfileAsync(string userId);
        Task UpdateProfileAsync(UpdateCompanyProfileDto dto, string userId);
        Task<IEnumerable<CompanyProfileDto>> GetAllAsync();

        Task<IEnumerable<Postulation>> GetPostulationsByJobAsync(int jobId);
        Task UpdatePostulationAsync(Postulation postulation);
    }
}
