using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using EmpleateRD.Application.Dtos.Job;
using EmpleateRD.Application.Services.Abstraction;
using EmpleateRD.Domain.Entities;
using EmpleateRD.Infrastructure.Repositories.Abstraction;
using EmpleateRD.Infrastructure.Repositories.Implementation;

namespace EmpleateRD.Application.Services.Implementation
{
    public class JobService : IJobService
    {
        private readonly IJobRepository _jobRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IMapper _mapper;

        public JobService(IJobRepository jobRepository, ICompanyRepository companyRepository, IMapper mapper)
        {
            _jobRepository = jobRepository;
            _companyRepository = companyRepository;
            _mapper = mapper;
        }

        public async Task CreateJobAsync(CreateJobDto dto, string userId)
        {
            var company = await _companyRepository.GetByUserIdAsync(userId);
            if (company == null)
                throw new InvalidOperationException("No company found for this user.");

            var job = _mapper.Map<Job>(dto);
            job.CompanyId = company.Id;

            await _jobRepository.CreateAsync(job);
        }

        public async Task<JobDto?> GetJobByIdAsync(int jobId)
        {
            var job = await _jobRepository.GetByIdAsync(jobId);
            if (job == null) return null;

            return _mapper.Map<JobDto>(job);
        }

        public async Task<IEnumerable<JobDto>> GetAllJobsAsync()
        {
            var jobs = await _jobRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<JobDto>>(jobs);
        }

        public async Task<IEnumerable<JobDto>> GetJobsByCompanyAsync(string userId)
        {
            var company = await _companyRepository.GetByUserIdAsync(userId);
            if (company == null)
                throw new InvalidOperationException("Company not found.");

            var jobs = await _jobRepository.GetByCompanyIdAsync(company.Id);
            return _mapper.Map<IEnumerable<JobDto>>(jobs);
        }

        public async Task UpdateJobAsync(UpdateJobDto dto, string userId)
        {
            var job = await _jobRepository.GetByIdAsync(dto.Id);
            if (job == null)
                throw new KeyNotFoundException("Job not found.");

            if (job.Company.UserId != userId)
                throw new UnauthorizedAccessException("Not allowed to update this job.");

            _mapper.Map(dto, job);
            await _jobRepository.UpdateAsync(job);
        }

        public async Task DeleteJobAsync(int jobId, string userId)
        {
            var job = await _jobRepository.GetByIdAsync(jobId);
            if (job == null)
                throw new KeyNotFoundException("Job not found.");

            if (job.Company.UserId != userId)
                throw new UnauthorizedAccessException("Not allowed to delete this job.");

            await _jobRepository.DeleteAsync(job);
        }
    }


}
