using AutoMapper;
using EmpleateRD.Application.Dtos.Candidate;
using EmpleateRD.Application.Services.Abstraction;
using EmpleateRD.Domain.Entities;
using EmpleateRD.Infrastructure.Repositories.Abstraction;

namespace EmpleateRD.Application.Services.Implementation
{
    public class CandidateService : ICandidateService
    {
        private readonly ICandidateRepository _candidateRepository;
        private readonly IMapper _mapper;

        public CandidateService(
            ICandidateRepository candidateRepository,
            IMapper mapper)
        {
            _candidateRepository = candidateRepository;
            _mapper = mapper;
        }

        public async Task CreateProfileAsync(
            CreateCandidateProfileDto dto,
            string userId)
        {
            var existing = await _candidateRepository.GetByUserIdAsync(userId);

            if (existing != null)
                throw new InvalidOperationException("El perfil del candidato ya existe.");

            var candidate = _mapper.Map<Candidate>(dto);
            candidate.UserId = userId;

            await _candidateRepository.CreateAsync(candidate);
        }

        public async Task<CandidateProfileDto?> GetProfileAsync(string userId)
        {
            var candidate = await _candidateRepository.GetByUserIdAsync(userId);

            if (candidate == null)
                return null;

            return _mapper.Map<CandidateProfileDto>(candidate);
        }

        public async Task UpdateProfileAsync(
            UpdateCandidateProfileDto dto,
            string userId)
        {
            var candidate = await _candidateRepository.GetByUserIdAsync(userId);

            if (candidate == null)
                throw new KeyNotFoundException("Perfil de candidato no encontrado.");

            // Mapea SOBRE la entidad existente
            _mapper.Map(dto, candidate);

            await _candidateRepository.UpdateAsync(candidate);
        }

        public async Task<IEnumerable<CandidateProfileDto>> GetAllAsync()
        {
            var candidates = await _candidateRepository.GetAllAsync();

            return _mapper.Map<IEnumerable<CandidateProfileDto>>(candidates);
        }

        public async Task<IEnumerable<CandidateProfileDto>> GetCandidatesByJobAsync(int jobId)
        {
            var postulations = await _candidateRepository.GetByJobAsync(jobId);

            var candidates = postulations
                .Select(p => p.Candidate)
                .Where(c => c != null)
                .Distinct();

            return _mapper.Map<IEnumerable<CandidateProfileDto>>(candidates);
        }
    }

}
