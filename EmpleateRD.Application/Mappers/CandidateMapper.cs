using AutoMapper;
using EmpleateRD.Application.Dtos.Candidate;
using EmpleateRD.Domain.Entities;

namespace EmpleateRD.Application.Mappers
{
    public class CandidateMapper : Profile
    {
        public CandidateMapper()
        {
            // DTO → Entity (CREATE)
            CreateMap<CreateCandidateProfileDto, Candidate>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.Skills,
                    opt => opt.MapFrom(src =>
                        src.Skills != null ? string.Join(",", src.Skills) : null))
                .ForMember(dest => dest.Languages,
                    opt => opt.MapFrom(src =>
                        src.Languages != null ? string.Join(",", src.Languages) : null))
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Applications, opt => opt.Ignore());

            // DTO → Entity (UPDATE)
            CreateMap<UpdateCandidateProfileDto, Candidate>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.Skills,
                    opt => opt.MapFrom(src =>
                        src.Skills != null ? string.Join(",", src.Skills) : null))
                .ForMember(dest => dest.Languages,
                    opt => opt.MapFrom(src =>
                        src.Languages != null ? string.Join(",", src.Languages) : null))
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Applications, opt => opt.Ignore());

            // Entity → DTO (RESPONSE)
            CreateMap<Candidate, CandidateProfileDto>()
     .ForMember(dest => dest.Skills,
         opt => opt.MapFrom(src =>
             string.IsNullOrEmpty(src.Skills)
                 ? new List<string>()
                 : src.Skills
                     .Split(',', StringSplitOptions.RemoveEmptyEntries)
                     .ToList()))
     .ForMember(dest => dest.Languages,
         opt => opt.MapFrom(src =>
             string.IsNullOrEmpty(src.Languages)
                 ? new List<string>()
                 : src.Languages
                     .Split(',', StringSplitOptions.RemoveEmptyEntries)
                     .ToList()));

        }
    }
}
