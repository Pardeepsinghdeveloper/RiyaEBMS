using MediatR;
using HotelStaffService.Application.Common;
using HotelStaffService.Application.DTOs;

namespace HotelStaffService.Application.Features.Staff.Queries
{
    public class GetStaffListQuery : IRequest<PagedResult<StaffMemberDto>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SortBy { get; set; }
        public bool SortDesc { get; set; }
        public string Department { get; set; }
        public bool? IsActive { get; set; }
        public string Search { get; set; }
    }
}