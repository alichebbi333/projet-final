using Application.Features.SmartphoneFeature.Commands;
using Application.Features.SmartphoneFeature.Dtos;
using Application.Features.TestFeature.Commands;
using Application.Features.TestFeature.Dtos;
using AutoMapper;
using Domain.Common;
using Domain.Entities;

namespace Application.Mappings
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            // Commands
            CreateMap<AddTestCommandNew, Test>();
            CreateMap<PagedList<Test>, PagedList<TestDTO>>().ReverseMap();

            //Dto
            CreateMap<Test, TestDTO>().ReverseMap();
            
            // Commands
            CreateMap<AddSmartphoneCommand, Smartphone>();
            CreateMap<PagedList<Smartphone>, PagedList<SmartphoneDTO>>().ReverseMap();

            //Dto
            CreateMap<Smartphone, SmartphoneDTO>().ReverseMap();

        }
    }
}
