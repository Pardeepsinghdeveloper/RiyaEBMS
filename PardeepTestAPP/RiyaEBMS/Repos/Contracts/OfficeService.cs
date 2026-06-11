using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using OfficeModel = RiyaEBMS.Repos.Office.Models.Office;
using RiyaEBMS.DTO;
using RiyaEBMS.Repos.IContracts;

namespace RiyaEBMS.Repos.Office
{
    public class OfficeService : IOfficeService
    {
        private readonly IOfficeRepository _repository;

        public OfficeService(IOfficeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ERP.OfficeDetailsDto> CreateAsync(ERP.CreateOfficeRequestDto request)
        {
            var office = new OfficeModel
            {
                EntityId = request.EntityId,
                OfficeName = request.OfficeName.Trim(),
                OfficeShortName = request.OfficeShortName.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Description)
                    ? null
                    : request.Description.Trim(),

                OfficeCode = GenerateOfficeCode(request.OfficeName),

                StatusId = 1, // Active
                CreatedBy = 1, // TODO: Replace with logged-in user id
                CreatedOn = DateTime.UtcNow
            };

            var created = await _repository.CreateAsync(office);

            return MapToDetailsDto(created);
        }

        public async Task<ERP.OfficeDetailsDto?> UpdateAsync(ERP.UpdateOfficeRequestDto request)
        {
            var existing = await _repository.GetByIdAsync(request.OfficeId);

            if (existing == null)
                return null;

            existing.OfficeName = request.OfficeName.Trim();
            existing.OfficeShortName = request.OfficeShortName.Trim();
            existing.Description = string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim();

            existing.ModifiedBy = 1; // TODO: Replace with logged-in user id
            existing.ModifiedOn = DateTime.UtcNow;

            var updated = await _repository.UpdateAsync(existing);

            return updated == null
                ? null
                : MapToDetailsDto(updated);
        }

        public async Task<ERP.OfficeDetailsDto?> GetByIdAsync(long officeId)
        {
            var office = await _repository.GetByIdAsync(officeId);

            return office == null
                ? null
                : MapToDetailsDto(office);
        }

        public async Task<ERP.PagedResponseDto<ERP.OfficeListDto>> SearchAsync(
            ERP.PagedRequestDto request)
        {
            var pageNumber = request.PageNumber > 0
                ? request.PageNumber
                : 1;

            var pageSize = request.PageSize > 0
                ? request.PageSize
                : 20;

            var searchText = string.IsNullOrWhiteSpace(request.SearchText)
                ? null
                : request.SearchText.Trim();

            var (items, totalCount) =
                await _repository.SearchAsync(pageNumber, pageSize, searchText);

            return new ERP.PagedResponseDto<ERP.OfficeListDto>
            {
                TotalRecords = totalCount,
                Items = items.Select(MapToListDto).ToList()
            };
        }

        private static ERP.OfficeDetailsDto MapToDetailsDto(OfficeModel office)
        {
            return new ERP.OfficeDetailsDto
            {
                OfficeId = office.OfficeId,
                OfficeCode = office.OfficeCode,
                OfficeName = office.OfficeName,
                OfficeShortName = office.OfficeShortName,
                Description = office.Description ?? string.Empty,

                Status = office.StatusId == 1
                    ? "Active"
                    : "Inactive",

                Addresses = new List<ERP.AddressDto>(),
                Contacts = new List<ERP.ContactDto>()
            };
        }

        private static ERP.OfficeListDto MapToListDto(OfficeModel office)
        {
            return new ERP.OfficeListDto
            {
                OfficeId = office.OfficeId,
                OfficeCode = office.OfficeCode,
                OfficeName = office.OfficeName,

                Status = office.StatusId == 1
                    ? "Active"
                    : "Inactive"
            };
        }

        private static string GenerateOfficeCode(string officeName)
        {
            if (string.IsNullOrWhiteSpace(officeName))
            {
                return $"OFF-{DateTime.UtcNow:yyyyMMddHHmmss}";
            }

            var token = Regex.Replace(
                officeName.Trim().ToUpperInvariant(),
                "[^A-Z0-9]+",
                string.Empty);

            if (token.Length > 10)
            {
                token = token[..10];
            }

            return $"OFF-{token}-{DateTime.UtcNow:yyyyMMddHHmmss}";
        }
    }
}
