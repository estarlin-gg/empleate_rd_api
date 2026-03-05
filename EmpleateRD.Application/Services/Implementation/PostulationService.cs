using AutoMapper;
using EmpleateRD.Application.Dtos.Postulation;
using EmpleateRD.Application.Services.Abstraction;
using EmpleateRD.Domain.Entities;
using EmpleateRD.Infrastructure.Repositories.Abstraction;

namespace EmpleateRD.Application.Services.Implementation
{
    public class PostulationService : IPostulationService
    {
        private readonly IPostulationRepository _postulationRepository;
        private readonly ICandidateRepository _candidateRepository;
        private readonly IJobRepository _jobRepository;
        private readonly IMapper _mapper;

        public PostulationService(
            IPostulationRepository postulationRepository,
            ICandidateRepository candidateRepository,
            IJobRepository jobRepository,
            IMapper mapper)
        {
            _postulationRepository = postulationRepository;
            _candidateRepository = candidateRepository;
            _jobRepository = jobRepository;
            _mapper = mapper;
        }


        public async Task ApplyToJobAsync(CreatePostulationDto dto, string userId)
        {
            var candidate = await _candidateRepository.GetByUserIdAsync(userId);
            if (candidate == null)
                throw new InvalidOperationException("Candidate profile not found.");

            var job = await _jobRepository.GetByIdAsync(dto.JobId);
            if (job == null)
                throw new InvalidOperationException("Job not found.");

            var existingPostulations = await _postulationRepository.GetAllPostulationByJob(job.Id);
            if (existingPostulations.Any(p => p.CandidateId == candidate.Id))
                throw new InvalidOperationException("You have already applied for this job.");

            var postulation = _mapper.Map<Postulation>(dto);
            postulation.CandidateId = candidate.Id;
            postulation.JobId = job.Id;

            await _postulationRepository.CreatePostulation(postulation);
        }


        public async Task UpdatePostulationAsync(UpdatePostulationDto dto, string userId)
        {
            var postulation = await _postulationRepository.GetPostulationById(dto.Id);
            if (postulation == null)
                throw new KeyNotFoundException("Postulation not found.");

            if (postulation.Candidate.UserId != userId)
                throw new UnauthorizedAccessException("Not allowed to update this postulation.");

            _mapper.Map(dto, postulation);

            await _postulationRepository.UpdatePostulation(postulation);
        }


        public async Task CancelPostulationAsync(int postulationId, string userId)
        {
            var postulation = await _postulationRepository.GetPostulationById(postulationId);
            if (postulation == null)
                throw new KeyNotFoundException("Postulation not found.");

            if (postulation.Candidate.UserId != userId)
                throw new UnauthorizedAccessException("Not allowed to cancel this postulation.");

            await _postulationRepository.DeletePostulation(postulation);
        }


        public async Task<PostulationDto?> GetPostulationByIdAsync(int postulationId)
        {
            var postulation = await _postulationRepository.GetPostulationById(postulationId);
            if (postulation == null) return null;
            return _mapper.Map<PostulationDto>(postulation);
        }


        public async Task<IEnumerable<PostulationDto>> GetPostulationsByJobAsync(int jobId)
        {
            var postulations = await _postulationRepository.GetAllPostulationByJob(jobId);
            return _mapper.Map<IEnumerable<PostulationDto>>(postulations);
        }


        public async Task<IEnumerable<PostulationDto>> GetPostulationsByCandidateAsync(string userId)
        {
            var postulations = await _postulationRepository.GetAllPostulationByCandidate(userId);
            return _mapper.Map<IEnumerable<PostulationDto>>(postulations);
        }
    }
}
