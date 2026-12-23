using API.Domain;
using API.DTOs;
using API.Entities;
using API.Extensions;
using AutoMapper;

namespace API.Helpers
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<AppUser, MemberDto>()
                .ForMember(dest => dest.PhotoUrl, opt => opt.MapFrom(src => 
                    src.Photos.FirstOrDefault(x => x.IsMain).Url))
                .ForMember(dest => dest.Age, opt => opt.MapFrom(
                    src => src.DateOfBirth.CalculateAge()))
                .ForMember(dest => dest.Introduction, opt => opt.MapFrom(src => ProfileLines.Of(src.Introduction)))
                .ForMember(dest => dest.LookingFor, opt => opt.MapFrom(src => ProfileLines.Of(src.LookingFor)))
                .ForMember(dest => dest.Interests, opt => opt.MapFrom(src => ProfileLines.Of(src.Interests)));
            CreateMap<Photo, PhotoDto>();
        }
    }
}
