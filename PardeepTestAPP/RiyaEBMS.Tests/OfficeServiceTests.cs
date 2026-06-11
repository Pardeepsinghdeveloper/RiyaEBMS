using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RiyaEBMS.DTO;
using RiyaEBMS.Repos.IContracts;
using RiyaEBMS.Repos.Office;
using RiyaEBMS.Repos.Office.Models;
using Xunit;

namespace RiyaEBMS.Tests
{
    public class OfficeServiceTests
    {
        private class InMemoryOfficeRepository : IOfficeRepository
        {
            private readonly List<Office> _store = new();
            private long _nextId = 1;

            public Task<Office?> GetByIdAsync(long officeId)
            {
                return Task.FromResult<Office?>(_store.SingleOrDefault(x => x.OfficeId == officeId));
            }

            public Task<Office> CreateAsync(Office office)
            {
                office.OfficeId = _nextId++;
                _store.Add(office);
                return Task.FromResult<Office>(office);
            }

            public Task<Office?> UpdateAsync(Office office)
            {
                var existing = _store.SingleOrDefault(x => x.OfficeId == office.OfficeId);
                if (existing == null) return Task.FromResult<Office?>(null);
                existing.OfficeName = office.OfficeName;
                existing.OfficeShortName = office.OfficeShortName;
                existing.Description = office.Description;
                existing.StatusId = office.StatusId;
                return Task.FromResult<Office?>(existing);
            }

            public Task<(List<Office> Items, long TotalCount)> SearchAsync(int pageNumber, int pageSize, string? searchText)
            {
                var query = _store.AsQueryable();
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query = query.Where(x => x.OfficeName.Contains(searchText) || x.OfficeShortName.Contains(searchText));
                }

                var total = query.LongCount();
                var items = query
                    .OrderBy(x => x.OfficeName)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return Task.FromResult((items, total));
            }
        }

        [Fact]
        public async Task CreateAsync_Should_Return_OfficeDetails_With_OfficeCode()
        {
            var repo = new InMemoryOfficeRepository();
            var service = new OfficeService(repo);
            var request = new ERP.CreateOfficeRequestDto
            {
                EntityId = 10,
                OfficeName = "New Office",
                OfficeShortName = "New",
                Description = "Testing office creation"
            };

            var result = await service.CreateAsync(request);

            Assert.NotNull(result);
            Assert.Equal(request.OfficeName, result.OfficeName);
            Assert.Equal(request.OfficeShortName, result.OfficeShortName);
            Assert.NotEmpty(result.OfficeCode);
            Assert.Equal("Active", result.Status);
        }

        [Fact]
        public async Task UpdateAsync_Should_Return_Null_When_NotFound()
        {
            var repo = new InMemoryOfficeRepository();
            var service = new OfficeService(repo);
            var request = new ERP.UpdateOfficeRequestDto
            {
                OfficeId = 999,
                OfficeName = "Updated",
                OfficeShortName = "Upd",
                Description = "Should not exist"
            };

            var result = await service.UpdateAsync(request);

            Assert.Null(result);
        }

        [Fact]
        public async Task SearchAsync_Should_Return_Filtered_Results()
        {
            var repo = new InMemoryOfficeRepository();
            var service = new OfficeService(repo);
            await service.CreateAsync(new ERP.CreateOfficeRequestDto
            {
                EntityId = 1,
                OfficeName = "Finance Office",
                OfficeShortName = "Fin",
                Description = "Finance"
            });
            await service.CreateAsync(new ERP.CreateOfficeRequestDto
            {
                EntityId = 1,
                OfficeName = "Human Resources",
                OfficeShortName = "HR",
                Description = "HR"
            });

            var result = await service.SearchAsync(new ERP.PagedRequestDto
            {
                PageNumber = 1,
                PageSize = 10,
                SearchText = "Finance"
            });

            Assert.Equal(1, result.TotalRecords);
            Assert.Single(result.Items);
            Assert.Equal("Finance Office", result.Items.First().OfficeName);
        }
    }
}

