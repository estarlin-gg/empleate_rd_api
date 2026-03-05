using EmpleateRD.Application.Dtos.Candidate;

namespace EmpleateRD.Application.Services.Abstraction
{
    public interface ICandidateService
    {
        Task CreateProfileAsync(CreateCandidateProfileDto dto, string userId);
        Task<CandidateProfileDto?> GetProfileAsync(string userId);
        Task UpdateProfileAsync(UpdateCandidateProfileDto dto, string userId);
        Task<IEnumerable<CandidateProfileDto>> GetAllAsync();
        Task<IEnumerable<CandidateProfileDto>> GetCandidatesByJobAsync(int jobId);
    }
}
