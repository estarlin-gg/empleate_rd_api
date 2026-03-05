using AutoMapper;
using EmpleateRD.Application.Dtos.Job;
using EmpleateRD.Domain.Entities;

namespace EmpleateRD.Application.Mappers
{
    public class JobMapper : Profile
    {
        public JobMapper()
        {
            CreateMap<CreateJobDto, Job>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CompanyId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Postulation, opt => opt.Ignore());

            CreateMap<UpdateJobDto, Job>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CompanyId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Postulation, opt => opt.Ignore());

            CreateMap<Job, JobDto>()
                .ForMember(j => j.CompanyName, op => op.MapFrom(t => t.Company.Name));
         
        }
    }
}
