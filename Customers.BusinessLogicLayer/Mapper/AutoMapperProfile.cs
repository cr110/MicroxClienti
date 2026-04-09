using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Customers.DataAccessLayer.Entities;
using Customers.SharedResources.DTOs;

namespace Customers.BusinessLogicLayer.Mapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            /*
            CreateMap<Booking, BookingDto>()
               .ForMember(dest => dest.StartTime,
               opt => opt.MapFrom(src => src.StartTime.ToString(@"hh\:mm")))
                .ReverseMap();*/
            CreateMap<Customer, CustomerDto>()
                .ReverseMap();
        }
    }
}
