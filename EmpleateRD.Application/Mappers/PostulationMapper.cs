using AutoMapper;
using EmpleateRD.Application.Dtos.Postulation;
using EmpleateRD.Domain.Entities;

namespace EmpleateRD.Application.Mappers
{
    public class PostulationMapper : Profile
    {
        public PostulationMapper()
        {
            CreateMap<CreatePostulationDto, Postulation>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => Domain.Enums.ApplicationStatus.Pending));

            CreateMap<UpdatePostulationDto, Postulation>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            CreateMap<Postulation, PostulationDto>()
                .ForMember(dest => dest.CandidateName, opt => opt.MapFrom(src => src.Candidate.User.UserName))
                .ForMember(dest => dest.JobTitle, opt => opt.MapFrom(src => src.Job.Title))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
        }
    }
}
