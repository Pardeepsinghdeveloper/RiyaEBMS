using System;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using FluentAssertions;
using Moq;
using Xunit;
using HotelStaffService.Application.Features.Staff.Handlers;
using HotelStaffService.Application.Interfaces;
using HotelStaffService.Domain.Entities;
using HotelStaffService.Application.DTOs;
using HotelStaffService.Application.Mapping;

namespace HotelStaffService.Tests.Handlers
{
    public class StaffHandlersTests
    {
        private readonly IMapper _mapper;

        public StaffHandlersTests()
        {
            var cfg = new MapperConfiguration(cfg => cfg.AddProfile<StaffProfile>());
            _mapper = cfg.CreateMapper();
        }

        [Fact]
        public async Task CreateStaff_Should_Add_Staff()
        {
            var uowMock = new Mock<IUnitOfWork>();
            var repoMock = new Mock<IRepository<StaffMember>>();
            repoMock.Setup(r => r.AddAsync(It.IsAny<StaffMember>())).Returns(Task.CompletedTask);
            uowMock.Setup(u => u.Repository<StaffMember>()).Returns(repoMock.Object);
            uowMock.Setup(u => u.CommitAsync()).ReturnsAsync(1);

            var handler = new StaffHandlers(uowMock.Object, _mapper);
            var cmd = new HotelStaffService.Application.Features.Staff.Commands.CreateStaffCommand
            {
                Staff = new CreateUpdateStaffMemberDto
                {
                    EmployeeCode = "T001",
                    FirstName = "Test",
                    LastName = "User",
                    Email = "test@example.com",
                    PhoneNumber = "+1234567890",
                    Department = "IT",
                    Designation = "Dev",
                    Salary = 5000m,
                    JoiningDate = DateTime.UtcNow,
                    IsActive = true
                }
            };

            var result = await handler.Handle(cmd, CancellationToken.None);

            result.Should().NotBeNull();
            result.EmployeeCode.Should().Be("T001");
            repoMock.Verify(r => r.AddAsync(It.IsAny<StaffMember>()), Times.Once);
            uowMock.Verify(u => u.CommitAsync(), Times.Once);
        }
    }
}