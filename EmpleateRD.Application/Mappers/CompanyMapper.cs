using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using EmpleateRD.Application.Dtos.Company;
using EmpleateRD.Domain.Entities;

namespace EmpleateRD.Application.Mappers
{
    public class CompanyMapper : Profile
    {
        public CompanyMapper()
        {
            // DTO → Entity (CREATE)
            CreateMap<CreateCompanyProfileDto, Company>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Jobs, opt => opt.Ignore());

            // DTO → Entity (UPDATE)
            CreateMap<UpdateCompanyProfileDto, Company>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Jobs, opt => opt.Ignore());

            // Entity → DTO (RESPONSE)
            CreateMap<Company, CompanyProfileDto>();
        }
    }
}
