using System.Threading.Tasks;
using RiyaEBMS.Repos.Organization.Models;

namespace RiyaEBMS.Repos.IContracts
{
	public interface IOrganizationRepository
	{
		Task<RiyaEBMS.Repos.Organization.Models.Organization> CreateAsync(RiyaEBMS.Repos.Organization.Models.Organization organization);
		Task<RiyaEBMS.Repos.Organization.Models.Organization?> UpdateAsync(RiyaEBMS.Repos.Organization.Models.Organization organization);
		Task<RiyaEBMS.Repos.Organization.Models.Organization?> GetByIdAsync(int id);
	}
}

