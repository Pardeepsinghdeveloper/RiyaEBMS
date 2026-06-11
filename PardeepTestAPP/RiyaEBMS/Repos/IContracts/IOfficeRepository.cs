using System.Collections.Generic;
using System.Threading.Tasks;
using OfficeModel = RiyaEBMS.Repos.Office.Models.Office;

namespace RiyaEBMS.Repos.IContracts
{
    public interface IOfficeRepository
    {
        Task<OfficeModel?> GetByIdAsync(long officeId);
        Task<OfficeModel> CreateAsync(OfficeModel office);
        Task<OfficeModel?> UpdateAsync(OfficeModel office);
        Task<(List<OfficeModel> Items, long TotalCount)> SearchAsync(int pageNumber, int pageSize, string? searchText);
    }
}

