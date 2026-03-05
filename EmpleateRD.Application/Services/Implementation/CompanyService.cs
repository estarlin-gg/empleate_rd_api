using AutoMapper;
using EmpleateRD.Application.Dtos.Company;
using EmpleateRD.Application.Services.Abstraction;
using EmpleateRD.Domain.Entities;
using EmpleateRD.Infrastructure.Repositories.Abstraction;

namespace EmpleateRD.Application.Services.Implementation
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IMapper _mapper;

        public CompanyService(ICompanyRepository companyRepository, IMapper mapper)
        {
            _companyRepository = companyRepository;
            _mapper = mapper;
        }

        public async Task CreateProfileAsync(CreateCompanyProfileDto dto, string userId)
        {
            var existing = await _companyRepository.GetByUserIdAsync(userId);
            if (existing != null)
                throw new InvalidOperationException("El perfil de la empresa ya existe.");

            var company = _mapper.Map<Company>(dto);
            company.UserId = userId;

            await _companyRepository.CreateAsync(company);
        }


        public async Task<CompanyProfileDto?> GetProfileAsync(string userId)
        {
            var company = await _companyRepository.GetByUserIdAsync(userId);
            if (company == null) return null;

            return _mapper.Map<CompanyProfileDto>(company);
        }

        public async Task UpdateProfileAsync(UpdateCompanyProfileDto dto, string userId)
        {
            var company = await _companyRepository.GetByUserIdAsync(userId);
            if (company == null)
                throw new KeyNotFoundException("Perfil de la empresa no encontrado.");

            _mapper.Map(dto, company);
            await _companyRepository.UpdateAsync(company);
        }


        public async Task<IEnumerable<CompanyProfileDto>> GetAllAsync()
        {
            var companies = await _companyRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<CompanyProfileDto>>(companies);
        }


        public async Task<IEnumerable<Postulation>> GetPostulationsByJobAsync(int jobId)
        {
            return await _companyRepository.GetPostulationsByJobAsync(jobId);
        }

        public async Task UpdatePostulationAsync(Postulation postulation)
        {
            await _companyRepository.UpdatePostulationAsync(postulation);
        }
    }
}
