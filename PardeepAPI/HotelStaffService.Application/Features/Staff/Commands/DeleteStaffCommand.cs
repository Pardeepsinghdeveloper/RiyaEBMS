using System;
using MediatR;

namespace HotelStaffService.Application.Features.Staff.Commands
{
    public class DeleteStaffCommand : IRequest
    {
        public Guid Id { get; set; }
    }
}