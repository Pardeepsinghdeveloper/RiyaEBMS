using System.Threading.Tasks;
using RiyaEBMS.DTO;

namespace RiyaEBMS.Repos.Entity
{
    public interface IEntityService
    {
        Task<EntityDetailsDto> CreateAsync(CreateEntityRequestDto request);
        Task<EntityDetailsDto?> UpdateAsync(UpdateEntityRequestDto request);
        Task<EntityDetailsDto?> GetByIdAsync(long entityId);
        Task<EntityPagedResponseDto<EntityListDto>> SearchAsync(EntityPagedRequestDto request);
    }
}

