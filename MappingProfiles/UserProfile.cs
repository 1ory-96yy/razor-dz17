using AutoMapper;
using WebApplication12.Models;
using WebApplication12.Dtos;
using System.Linq;

namespace WebApplication12.MappingProfiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserDto>();
            CreateMap<Address, AddressDto>();
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.Roles, opt => opt.MapFrom(src => src.Roles
                    .Where(r => r.Name != "Guest")
                    .Select(r => r.Name)
                    .ToList()));
        }
    }
}