using AutoMapper;
using WebApplication12.Models;
using WebApplication12.Dtos;
using System.Linq;

namespace WebApplication12.MappingProfiles
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.Name))
                .ForMember(dest => dest.TotalItems, opt => opt.MapFrom(src => src.Items.Sum(i => i.Quantity)))
                .ForMember(dest => dest.ProductNames, opt => opt.MapFrom(src => src.Items.Select(i => i.ProductName).ToList()));
        }
    }
}