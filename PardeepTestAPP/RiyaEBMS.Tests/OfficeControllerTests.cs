using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using RiyaEBMS.DTO;
using RiyaEBMS.Repos.Office;
using RiyaEBMS.Repos.Validators.Office;
using Xunit;

namespace RiyaEBMS.Tests
{
    public class OfficeControllerTests
    {
        private class FakeOfficeService : IOfficeService
        {
            private readonly List<ERP.OfficeDetailsDto> _offices = new();
            private long _nextId = 1;

            public Task<ERP.OfficeDetailsDto> CreateAsync(ERP.CreateOfficeRequestDto request)
            {
                var result = new ERP.OfficeDetailsDto
                {
                    OfficeId = _nextId++,
                    OfficeCode = "OFF-TEST-0001",
                    OfficeName = request.OfficeName,
                    OfficeShortName = request.OfficeShortName,
                    Description = request.Description,
                    Status = "Active",
                    Addresses = new List<ERP.AddressDto>(),
                    Contacts = new List<ERP.ContactDto>()
                };
                _offices.Add(result);
                return Task.FromResult(result);
            }

            public Task<ERP.OfficeDetailsDto?> GetByIdAsync(long officeId)
            {
                return Task.FromResult(_offices.SingleOrDefault(x => x.OfficeId == officeId));
            }

            public Task<ERP.PagedResponseDto<ERP.OfficeListDto>> SearchAsync(ERP.PagedRequestDto request)
            {
                var items = _offices.Select(x => new ERP.OfficeListDto
                {
                    OfficeId = x.OfficeId,
                    OfficeCode = x.OfficeCode,
                    OfficeName = x.OfficeName,
                    Status = x.Status
                }).ToList();

                return Task.FromResult(new ERP.PagedResponseDto<ERP.OfficeListDto>
                {
                    TotalRecords = items.Count,
                    Items = items
                });
            }

            public Task<ERP.OfficeDetailsDto?> UpdateAsync(ERP.UpdateOfficeRequestDto request)
            {
                var existing = _offices.SingleOrDefault(x => x.OfficeId == request.OfficeId);
                if (existing == null) return Task.FromResult<ERP.OfficeDetailsDto?>(null);
                existing.OfficeName = request.OfficeName;
                existing.OfficeShortName = request.OfficeShortName;
                existing.Description = request.Description;
                return Task.FromResult<ERP.OfficeDetailsDto?>(existing);
            }
        }

        [Fact]
        public async Task Create_ReturnsBadRequest_WhenModelIsInvalid()
        {
            var service = new FakeOfficeService();
            var controller = new Repos.Controllers.OfficeController(
                service,
                new CreateOfficeRequestDtoValidator(),
                new UpdateOfficeRequestDtoValidator());

            var request = new ERP.CreateOfficeRequestDto();
            var result = await controller.Create(request);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task Create_ReturnsCreatedAtAction_WhenModelIsValid()
        {
            var service = new FakeOfficeService();
            var controller = new Repos.Controllers.OfficeController(
                service,
                new CreateOfficeRequestDtoValidator(),
                new UpdateOfficeRequestDtoValidator());

            var request = new ERP.CreateOfficeRequestDto
            {
                EntityId = 1,
                OfficeName = "Test Office",
                OfficeShortName = "Test",
                Description = "Test description"
            };

            var result = await controller.Create(request);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(nameof(Repos.Controllers.OfficeController.GetById), createdResult.ActionName);
        }

        [Fact]
        public async Task Update_ReturnsNotFound_WhenOfficeMissing()
        {
            var service = new FakeOfficeService();
            var controller = new Repos.Controllers.OfficeController(
                service,
                new CreateOfficeRequestDtoValidator(),
                new UpdateOfficeRequestDtoValidator());

            var request = new ERP.UpdateOfficeRequestDto
            {
                OfficeId = 999,
                OfficeName = "Not Found",
                OfficeShortName = "NF",
                Description = "Missing"
            };

            var result = await controller.Update(999, request);

            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}

