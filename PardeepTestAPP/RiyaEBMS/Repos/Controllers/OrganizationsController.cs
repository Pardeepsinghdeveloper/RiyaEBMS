using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RiyaEBMS.Repos.IContracts;
using RiyaEBMS.Repos.Organization.Models;

namespace RiyaEBMS.Repos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrganizationsController : ControllerBase
    {
        private readonly IOrganizationRepository _repo;

        public OrganizationsController(IOrganizationRepository repo)
        {
            _repo = repo;
        }

        // POST: api/organizations
        [HttpPost]
        public async Task<ActionResult<RiyaEBMS.Repos.Organization.Models.Organization>> Create([FromBody] RiyaEBMS.Repos.Organization.Models.Organization organization)
        {
            var created = await _repo.CreateAsync(organization);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // GET: api/organizations/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RiyaEBMS.Repos.Organization.Models.Organization>> GetById(int id)
        {
            var org = await _repo.GetByIdAsync(id);
            if (org == null) return NotFound();
            return Ok(org);
        }

        // PUT: api/organizations/5
        [HttpPut("{id}")]
        public async Task<ActionResult<RiyaEBMS.Repos.Organization.Models.Organization>> Update(int id, [FromBody] RiyaEBMS.Repos.Organization.Models.Organization organization)
        {
            if (id != organization.Id) return BadRequest();

            var updated = await _repo.UpdateAsync(organization);
            if (updated == null) return NotFound();
            return Ok(updated);
        }
    }
}

