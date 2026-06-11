using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Xunit;
using RiyaEBMS.Repos.Controllers;
using RiyaEBMS.Repos.IContracts;
using RiyaEBMS.Repos.Organization.Models;
using System.Collections.Concurrent;

namespace RiyaEBMS.Tests
{
    public class OrganizationsControllerTests
    {
        private class InMemoryRepo : IOrganizationRepository
        {
            private readonly ConcurrentDictionary<int, Organization> _store = new();
            private int _id = 0;

            public Task<RiyaEBMS.Repos.Organization.Models.Organization> CreateAsync(RiyaEBMS.Repos.Organization.Models.Organization organization)
            {
                var id = System.Threading.Interlocked.Increment(ref _id);
                organization.Id = id;
                _store[id] = organization;
                return Task.FromResult(organization);
            }

            public Task<RiyaEBMS.Repos.Organization.Models.Organization?> GetByIdAsync(int id)
            {
                _store.TryGetValue(id, out var org);
                return Task.FromResult(org);
            }

            public Task<RiyaEBMS.Repos.Organization.Models.Organization?> UpdateAsync(RiyaEBMS.Repos.Organization.Models.Organization organization)
            {
                if (!_store.ContainsKey(organization.Id)) return Task.FromResult<RiyaEBMS.Repos.Organization.Models.Organization?>(null);
                _store[organization.Id] = organization;
                return Task.FromResult<RiyaEBMS.Repos.Organization.Models.Organization?>(organization);
            }
        }

        [Fact]
        public async Task Create_ReturnsCreatedAtAction()
        {
            var repo = new InMemoryRepo();
            var controller = new OrganizationsController(repo);

            var org = new RiyaEBMS.Repos.Organization.Models.Organization { Name = "Test Org", Address = "Addr" };
            var actionResult = await controller.Create(org);

            Assert.IsType<CreatedAtActionResult>(actionResult.Result);
            var created = (actionResult.Result as CreatedAtActionResult)!.Value as Organization;
            Assert.NotNull(created);
            Assert.Equal(1, created!.Id);
        }

        [Fact]
        public async Task Update_ReturnsOk_WhenExists()
        {
            var repo = new InMemoryRepo();
            var controller = new OrganizationsController(repo);

            var created = await repo.CreateAsync(new RiyaEBMS.Repos.Organization.Models.Organization { Name = "Original", Address = "A" });
            created.Name = "Updated";

            var updateResult = await controller.Update(created.Id, created);
            Assert.IsType<OkObjectResult>(updateResult.Result);
            var updated = (updateResult.Result as OkObjectResult)!.Value as Organization;
            Assert.NotNull(updated);
            Assert.Equal("Updated", updated!.Name);
        }
    }
}

