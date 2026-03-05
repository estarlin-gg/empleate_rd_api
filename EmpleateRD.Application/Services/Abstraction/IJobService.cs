using EmpleateRD.Application.Dtos.Job;

namespace EmpleateRD.Application.Services.Abstraction
{
    public interface IJobService
    {

        Task CreateJobAsync(CreateJobDto dto, string userId);
        Task<JobDto?> GetJobByIdAsync(int jobId);
        Task<IEnumerable<JobDto>> GetJobsByCompanyAsync(string userId);
        Task<IEnumerable<JobDto>> GetAllJobsAsync();
        Task UpdateJobAsync(UpdateJobDto dto, string userId);
        Task DeleteJobAsync(int jobId, string userId);
    }
}
