using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using RiyaEBMS.DTO;
using EntityModel = RiyaEBMS.Repos.Entity.Models.Entity;
using RiyaEBMS.Repos.IContracts;

namespace RiyaEBMS.Repos.Entity
{
    public class EntityService : IEntityService
    {
        private readonly IEntityRepository _repository;

        public EntityService(IEntityRepository repository)
        {
            _repository = repository;
        }

        public async Task<EntityDetailsDto> CreateAsync(CreateEntityRequestDto request)
        {
            var entity = new EntityModel
            {
                OrganizationId = request.OrganizationId,
                EntityCode = GenerateEntityCode(request.EntityName),
                EntityName = request.EntityName.Trim(),
                EntityShortName = string.IsNullOrWhiteSpace(request.EntityShortName)
                    ? null
                    : request.EntityShortName.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Description)
                    ? null
                    : request.Description.Trim(),
                StatusId = 1,
                CreatedBy = 1,
                CreatedOn = DateTime.UtcNow
            };

            var created = await _repository.CreateAsync(entity);
            return MapToDetailsDto(created);
        }

        public async Task<EntityDetailsDto?> UpdateAsync(UpdateEntityRequestDto request)
        {
            var existing = await _repository.GetByIdAsync(request.EntityId);
            if (existing == null)
                return null;

            existing.EntityName = request.EntityName.Trim();
            existing.EntityShortName = string.IsNullOrWhiteSpace(request.EntityShortName)
                ? null
                : request.EntityShortName.Trim();
            existing.Description = string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim();
            existing.ModifiedBy = 1;
            existing.ModifiedOn = DateTime.UtcNow;

            var updated = await _repository.UpdateAsync(existing);
            return updated == null ? null : MapToDetailsDto(updated);
        }

        public async Task<EntityDetailsDto?> GetByIdAsync(long entityId)
        {
            var entity = await _repository.GetByIdAsync(entityId);
            return entity == null ? null : MapToDetailsDto(entity);
        }

        public async Task<EntityPagedResponseDto<EntityListDto>> SearchAsync(EntityPagedRequestDto request)
        {
            var pageNumber = request.PageNumber > 0 ? request.PageNumber : 1;
            var pageSize = request.PageSize > 0 ? request.PageSize : 20;
            var searchText = string.IsNullOrWhiteSpace(request.SearchText)
                ? null
                : request.SearchText.Trim();

            var (items, totalCount) = await _repository.SearchAsync(pageNumber, pageSize, searchText);

            return new EntityPagedResponseDto<EntityListDto>
            {
                TotalRecords = totalCount,
                Items = items.Select(MapToListDto).ToList()
            };
        }

        private static EntityDetailsDto MapToDetailsDto(EntityModel entity)
        {
            return new EntityDetailsDto
            {
                EntityId = entity.EntityId,
                EntityCode = entity.EntityCode,
                EntityName = entity.EntityName,
                EntityShortName = entity.EntityShortName ?? string.Empty,
                Description = entity.Description ?? string.Empty,
                Status = entity.StatusId == 1 ? "Active" : "Inactive"
            };
        }

        private static EntityListDto MapToListDto(EntityModel entity)
        {
            return new EntityListDto
            {
                EntityId = entity.EntityId,
                EntityCode = entity.EntityCode,
                EntityName = entity.EntityName,
                Status = entity.StatusId == 1 ? "Active" : "Inactive"
            };
        }

        private static string GenerateEntityCode(string entityName)
        {
            if (string.IsNullOrWhiteSpace(entityName))
            {
                return $"ENT-{DateTime.UtcNow:yyyyMMddHHmmss}";
            }

            var token = Regex.Replace(entityName.Trim().ToUpperInvariant(), "[^A-Z0-9]+", string.Empty);
            if (token.Length > 10)
            {
                token = token[..10];
            }

            return $"ENT-{token}-{DateTime.UtcNow:yyyyMMddHHmmss}";
        }
    }
}

