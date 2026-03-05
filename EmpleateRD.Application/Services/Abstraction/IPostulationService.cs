using EmpleateRD.Application.Dtos.Postulation;

namespace EmpleateRD.Application.Services.Abstraction
{
    public interface IPostulationService
    {
        Task ApplyToJobAsync(CreatePostulationDto dto, string userId);
        Task UpdatePostulationAsync(UpdatePostulationDto dto, string userId);
        Task CancelPostulationAsync(int postulationId, string userId);

        Task<PostulationDto?> GetPostulationByIdAsync(int postulationId);
        Task<IEnumerable<PostulationDto>> GetPostulationsByJobAsync(int jobId);
        Task<IEnumerable<PostulationDto>> GetPostulationsByCandidateAsync(string userId);
    }
}
