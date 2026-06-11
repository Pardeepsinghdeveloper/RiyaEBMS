using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RiyaEBMS.Repos.Contexts;
using RiyaEBMS.Repos.IContracts;
using RiyaEBMS.Repos.Organization.Models;

namespace RiyaEBMS.Repos.Organization
{
    public class OrganizationRepository : IOrganizationRepository
    {
        private readonly OrganizationDbContext _db;

        public OrganizationRepository(OrganizationDbContext db)
        {
            _db = db;
        }

        public async Task<RiyaEBMS.Repos.Organization.Models.Organization> CreateAsync(RiyaEBMS.Repos.Organization.Models.Organization organization)
        {
            _db.Organizations.Add(organization);
            await _db.SaveChangesAsync();
            return organization;
        }

        public async Task<RiyaEBMS.Repos.Organization.Models.Organization?> UpdateAsync(RiyaEBMS.Repos.Organization.Models.Organization organization)
        {
            var existing = await _db.Organizations.FindAsync(organization.Id);
            if (existing == null) return null;

            existing.Name = organization.Name;
            existing.Address = organization.Address;

            await _db.SaveChangesAsync();
            return existing;
        }

        public Task<RiyaEBMS.Repos.Organization.Models.Organization?> GetByIdAsync(int id) => _db.Organizations.FindAsync(id).AsTask();
    }
}

