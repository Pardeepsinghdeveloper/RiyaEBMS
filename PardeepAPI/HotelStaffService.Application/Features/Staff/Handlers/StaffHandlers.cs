using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using HotelStaffService.Application.DTOs;
using HotelStaffService.Application.Features.Staff.Commands;
using HotelStaffService.Application.Features.Staff.Queries;
using HotelStaffService.Application.Common;
using HotelStaffService.Application.Interfaces;
using HotelStaffService.Domain.Entities;

namespace HotelStaffService.Application.Features.Staff.Handlers
{
    public class StaffHandlers :
        IRequestHandler<CreateStaffCommand, StaffMemberDto>,
        IRequestHandler<UpdateStaffCommand, StaffMemberDto>,
        IRequestHandler<DeleteStaffCommand>,
        IRequestHandler<GetStaffByIdQuery, StaffMemberDto>,
        IRequestHandler<GetStaffListQuery, PagedResult<StaffMemberDto>>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public StaffHandlers(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<StaffMemberDto> Handle(CreateStaffCommand request, CancellationToken cancellationToken)
        {
            var repo = _uow.Repository<StaffMember>();
            var entity = _mapper.Map<StaffMember>(request.Staff);
            entity.Id = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            entity.IsDeleted = false;
            await repo.AddAsync(entity);
            await _uow.CommitAsync();
            return _mapper.Map<StaffMemberDto>(entity);
        }

        public async Task<StaffMemberDto> Handle(UpdateStaffCommand request, CancellationToken cancellationToken)
        {
            var repo = _uow.Repository<StaffMember>();
            var existing = await repo.GetByIdAsync(request.Id);
            if (existing == null || existing.IsDeleted) return null;
            _mapper.Map(request.Staff, existing);
            existing.UpdatedAt = DateTime.UtcNow;
            repo.Update(existing);
            await _uow.CommitAsync();
            return _mapper.Map<StaffMemberDto>(existing);
        }

        public async Task<Unit> Handle(DeleteStaffCommand request, CancellationToken cancellationToken)
        {
            var repo = _uow.Repository<StaffMember>();
            var existing = await repo.GetByIdAsync(request.Id);
            if (existing == null || existing.IsDeleted) return Unit.Value;
            existing.IsDeleted = true;
            existing.UpdatedAt = DateTime.UtcNow;
            repo.Update(existing);
            await _uow.CommitAsync();
            return Unit.Value;
        }

        public async Task<StaffMemberDto> Handle(GetStaffByIdQuery request, CancellationToken cancellationToken)
        {
            var repo = _uow.Repository<StaffMember>();
            var existing = await repo.GetByIdAsync(request.Id);
            if (existing == null || existing.IsDeleted) return null;
            return _mapper.Map<StaffMemberDto>(existing);
        }

        public async Task<PagedResult<StaffMemberDto>> Handle(GetStaffListQuery request, CancellationToken cancellationToken)
        {
            var repo = _uow.Repository<StaffMember>();
            var all = (await repo.GetAllAsync()).AsQueryable();
            all = all.Where(s => !s.IsDeleted);
            if (!string.IsNullOrWhiteSpace(request.Department))
                all = all.Where(s => s.Department == request.Department);
            if (request.IsActive.HasValue)
                all = all.Where(s => s.IsActive == request.IsActive.Value);
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var q = request.Search.ToLower();
                all = all.Where(s => s.EmployeeCode.ToLower().Contains(q)
                    || s.FirstName.ToLower().Contains(q)
                    || s.LastName.ToLower().Contains(q));
            }
            if (!string.IsNullOrWhiteSpace(request.SortBy))
            {
                if (request.SortBy.Equals("salary", StringComparison.OrdinalIgnoreCase))
                    all = request.SortDesc ? all.OrderByDescending(s => s.Salary) : all.OrderBy(s => s.Salary);
                else if (request.SortBy.Equals("joiningdate", StringComparison.OrdinalIgnoreCase))
                    all = request.SortDesc ? all.OrderByDescending(s => s.JoiningDate) : all.OrderBy(s => s.JoiningDate);
            }
            var total = all.Count();
            var items = all.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToList();
            return new PagedResult<StaffMemberDto>
            {
                TotalCount = total,
                Items = _mapper.Map<System.Collections.Generic.IEnumerable<StaffMemberDto>>(items)
            };
        }
    }
}