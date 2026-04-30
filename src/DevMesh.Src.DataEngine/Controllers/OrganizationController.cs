using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DevMesh.Src.DataEngine.Core.Services;
using DevMesh.Src.DataEngine.Mappers;
using DevMesh.Src.DataEngine.Models.Organizations;
using Microsoft.AspNetCore.Mvc;

namespace DevMesh.Src.DataEngine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrganizationController : ControllerBase
    {
        private readonly IOrganizationService _organizationService;

        public OrganizationController(IOrganizationService organizationService)
        {
            _organizationService = organizationService;
        }

        /// <summary>
        /// Retrieves an organization by its unique identifier.
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(OrganizationResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var org = await _organizationService.GetByIdAsync(id, cancellationToken);
            if (org == null) return NotFound();
            return Ok(OrganizationMapper.ToResponse(org));
        }

        /// <summary>
        /// Retrieves all organizations.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<OrganizationResponse>), 200)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var orgs = await _organizationService.GetAllAsync(cancellationToken);
            return Ok(orgs.Select(OrganizationMapper.ToResponse).ToList());
        }

        /// <summary>
        /// Creates a new organization.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(OrganizationResponse), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] CreateOrganizationRequest request, CancellationToken cancellationToken)
        {
            var org = await _organizationService.CreateAsync(request.Name, request.Description ?? string.Empty, cancellationToken);
            var response = OrganizationMapper.ToResponse(org);
            return CreatedAtAction(nameof(GetById), new { id = org.Id }, response);
        }

        /// <summary>
        /// Updates the name and description of an existing organization.
        /// </summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(OrganizationResponse), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateOrganizationRequest request, CancellationToken cancellationToken)
        {
            var org = await _organizationService.UpdateAsync(id, request.Name, request.Description ?? string.Empty, cancellationToken);
            if (org == null) return NotFound();
            return Ok(OrganizationMapper.ToResponse(org));
        }

        /// <summary>
        /// Deletes an organization by its unique identifier.
        /// </summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var org = await _organizationService.GetByIdAsync(id, cancellationToken);
            if (org == null) return NotFound();
            await _organizationService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
