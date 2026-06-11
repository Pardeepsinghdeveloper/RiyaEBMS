using System;
using MediatR;
using HotelStaffService.Application.DTOs;

namespace HotelStaffService.Application.Features.Staff.Queries
{
    public class GetStaffByIdQuery : IRequest<StaffMemberDto>
    {
        public Guid Id { get; set; }
    }
}