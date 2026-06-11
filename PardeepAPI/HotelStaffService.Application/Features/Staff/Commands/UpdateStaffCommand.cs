using System;
using MediatR;
using HotelStaffService.Application.DTOs;

namespace HotelStaffService.Application.Features.Staff.Commands
{
    public class UpdateStaffCommand : IRequest<StaffMemberDto>
    {
        public Guid Id { get; set; }
        public CreateUpdateStaffMemberDto Staff { get; set; }
    }
}