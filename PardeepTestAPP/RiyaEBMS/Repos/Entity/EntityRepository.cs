using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EntityModel = RiyaEBMS.Repos.Entity.Models.Entity;
using RiyaEBMS.Repos.Contexts;
using RiyaEBMS.Repos.IContracts;

namespace RiyaEBMS.Repos.Entity
{
    public class EntityRepository : IEntityRepository
    {
        private readonly EntityDbContext _db;

        public EntityRepository(EntityDbContext db)
        {
            _db = db;
        }

        public async Task<EntityModel> CreateAsync(EntityModel entity)
        {
            _db.Entities.Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task<EntityModel?> UpdateAsync(EntityModel entity)
        {
            var existing = await _db.Entities.FindAsync(entity.EntityId);
            if (existing == null)
            {
                return null;
            }

            existing.EntityName = entity.EntityName;
            existing.EntityShortName = entity.EntityShortName;
            existing.Description = entity.Description;
            existing.StatusId = entity.StatusId;
            existing.ModifiedBy = entity.ModifiedBy;
            existing.ModifiedOn = entity.ModifiedOn;

            await _db.SaveChangesAsync();
            return existing;
        }

        public async Task<EntityModel?> GetByIdAsync(long entityId)
        {
            return await _db.Entities
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.EntityId == entityId);
        }

        public async Task<(List<EntityModel> Items, long TotalCount)> SearchAsync(
            int pageNumber,
            int pageSize,
            string? searchText)
        {
            IQueryable<EntityModel> query = _db.Entities.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(x =>
                    x.EntityName.Contains(searchText) ||
                    (x.EntityShortName != null && x.EntityShortName.Contains(searchText)) ||
                    x.EntityCode.Contains(searchText));
            }

            var totalCount = await query.LongCountAsync();
            var items = await query
                .OrderBy(x => x.EntityName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}

