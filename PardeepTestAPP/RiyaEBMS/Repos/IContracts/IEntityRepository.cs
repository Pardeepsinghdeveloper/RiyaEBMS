using System.Collections.Generic;
using System.Threading.Tasks;
using EntityModel = RiyaEBMS.Repos.Entity.Models.Entity;

namespace RiyaEBMS.Repos.IContracts
{
    public interface IEntityRepository
    {
        Task<EntityModel?> GetByIdAsync(long entityId);
        Task<EntityModel> CreateAsync(EntityModel entity);
        Task<EntityModel?> UpdateAsync(EntityModel entity);
        Task<(List<EntityModel> Items, long TotalCount)> SearchAsync(int pageNumber, int pageSize, string? searchText);
    }
}

