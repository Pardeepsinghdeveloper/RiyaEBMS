using MediatR;
using HotelStaffService.Application.DTOs;

namespace HotelStaffService.Application.Features.Staff.Commands
{
    public class CreateStaffCommand : IRequest<StaffMemberDto>
    {
        public CreateUpdateStaffMemberDto Staff { get; set; }
    }
}