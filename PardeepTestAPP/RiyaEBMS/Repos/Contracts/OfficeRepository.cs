using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OfficeModel = RiyaEBMS.Repos.Office.Models.Office;
using RiyaEBMS.Repos.Contexts;
using RiyaEBMS.Repos.IContracts;

namespace RiyaEBMS.Repos.Office
{
    public class OfficeRepository : IOfficeRepository
    {
        private readonly OfficeDbContext _db;

        public OfficeRepository(OfficeDbContext db)
        {
            _db = db;
        }

        public async Task<OfficeModel> CreateAsync(OfficeModel office)
        {
            _db.Offices.Add(office);
            await _db.SaveChangesAsync();
            return office;
        }

        public async Task<OfficeModel?> UpdateAsync(OfficeModel office)
        {
            var existing = await _db.Offices.FindAsync(office.OfficeId);

            if (existing == null)
                return null;

            existing.OfficeName = office.OfficeName;
            existing.OfficeShortName = office.OfficeShortName;
            existing.Description = office.Description;
            existing.StatusId = office.StatusId;

            existing.ModifiedBy = office.ModifiedBy;
            existing.ModifiedOn = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return existing;
        }

        public async Task<OfficeModel?> GetByIdAsync(long officeId)
        {
            return await _db.Offices
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.OfficeId == officeId);
        }

        public async Task<(List<OfficeModel> Items, long TotalCount)> SearchAsync(
            int pageNumber,
            int pageSize,
            string? searchText)
        {
            IQueryable<OfficeModel> query = _db.Offices.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(x =>
                    x.OfficeName.Contains(searchText) ||
                    x.OfficeShortName.Contains(searchText) ||
                    x.OfficeCode.Contains(searchText));
            }

            var totalCount = await query.LongCountAsync();

            var items = await query
                .OrderBy(x => x.OfficeName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
