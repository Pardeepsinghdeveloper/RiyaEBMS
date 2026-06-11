using System.Threading.Tasks;
using RiyaEBMS.DTO;

namespace RiyaEBMS.Repos.Office
{
    public interface IOfficeService
    {
        Task<ERP.OfficeDetailsDto> CreateAsync(ERP.CreateOfficeRequestDto request);
        Task<ERP.OfficeDetailsDto?> UpdateAsync(ERP.UpdateOfficeRequestDto request);
        Task<ERP.OfficeDetailsDto?> GetByIdAsync(long officeId);
        Task<ERP.PagedResponseDto<ERP.OfficeListDto>> SearchAsync(ERP.PagedRequestDto request);
    }
}

