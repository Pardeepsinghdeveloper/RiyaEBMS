using AutoMapper;
using HotelStaffService.Application.DTOs;
using HotelStaffService.Domain.Entities;

namespace HotelStaffService.Application.Mapping
{
    public class StaffProfile : Profile
    {
        public StaffProfile()
        {
            CreateMap<StaffMember, StaffMemberDto>().ReverseMap();
            CreateMap<CreateUpdateStaffMemberDto, StaffMember>();
        }
    }
}