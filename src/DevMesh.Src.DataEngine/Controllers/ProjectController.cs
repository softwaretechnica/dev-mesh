using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DevMesh.Src.DataEngine.Core.Services;
using DevMesh.Src.DataEngine.Mappers;
using DevMesh.Src.DataEngine.Models.Projects;
using Microsoft.AspNetCore.Mvc;

namespace DevMesh.Src.DataEngine.Controllers
{
    /// <summary>
    /// Exposes project management endpoints.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService _projectService;

        /// <summary>
        /// Initializes a new instance of <see cref="ProjectController"/>.
        /// </summary>
        /// <param name="projectService">The project service.</param>
        public ProjectController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        /// <summary>
        /// Retrieves a project by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the project.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// 200 with a <see cref="ProjectResponse"/>, or 404 if the project does not exist.
        /// </returns>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ProjectResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var project = await _projectService.GetByIdAsync(id, cancellationToken);
            if (project == null)
                return NotFound();

            return Ok(ProjectMapper.ToResponse(project));
        }

        /// <summary>
        /// Retrieves all projects belonging to a given organization.
        /// </summary>
        /// <param name="organizationId">The identifier of the organization.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// 200 with a list of <see cref="ProjectSummaryResponse"/>.
        /// </returns>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<ProjectSummaryResponse>), 200)]
        public async Task<IActionResult> GetByOrganization([FromQuery] Guid organizationId, CancellationToken cancellationToken)
        {
            var projects = await _projectService.GetByOrganizationAsync(organizationId, cancellationToken);
            return Ok(projects.Select(ProjectMapper.ToSummaryResponse).ToList());
        }

        /// <summary>
        /// Creates a new project.
        /// </summary>
        /// <param name="request">The project creation request.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// 201 with the created <see cref="ProjectResponse"/>.
        /// </returns>
        [HttpPost]
        [ProducesResponseType(typeof(ProjectResponse), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] CreateProjectRequest request, CancellationToken cancellationToken)
        {
            var project = await _projectService.CreateAsync(
                request.OrganizationId,
                request.Name,
                request.Description,
                cancellationToken);

            var response = ProjectMapper.ToResponse(project);
            return CreatedAtAction(nameof(GetById), new { id = project.Id }, response);
        }

        /// <summary>
        /// Updates the display name and description of an existing project.
        /// </summary>
        /// <param name="id">The unique identifier of the project to update.</param>
        /// <param name="request">The update request.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// 200 with the updated <see cref="ProjectResponse"/>, or 404 if the project does not exist.
        /// </returns>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ProjectResponse), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProjectRequest request, CancellationToken cancellationToken)
        {
            var project = await _projectService.UpdateDetailsAsync(id, request.Name, request.Description, cancellationToken);
            if (project == null)
                return NotFound();

            return Ok(ProjectMapper.ToResponse(project));
        }

        /// <summary>
        /// Transitions a project to <c>Active</c> status.
        /// </summary>
        /// <param name="id">The unique identifier of the project to activate.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// 200 with the updated <see cref="ProjectResponse"/>, or 404 if the project does not exist.
        /// </returns>
        [HttpPut("{id:guid}/activate")]
        [ProducesResponseType(typeof(ProjectResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken)
        {
            var project = await _projectService.ActivateAsync(id, cancellationToken);
            if (project == null)
                return NotFound();

            return Ok(ProjectMapper.ToResponse(project));
        }

        /// <summary>
        /// Transitions a project to <c>Archived</c> status.
        /// </summary>
        /// <param name="id">The unique identifier of the project to archive.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// 200 with the updated <see cref="ProjectResponse"/>, or 404 if the project does not exist.
        /// </returns>
        [HttpPut("{id:guid}/archive")]
        [ProducesResponseType(typeof(ProjectResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Archive(Guid id, CancellationToken cancellationToken)
        {
            var project = await _projectService.ArchiveAsync(id, cancellationToken);
            if (project == null)
                return NotFound();

            return Ok(ProjectMapper.ToResponse(project));
        }

        /// <summary>
        /// Deletes a project by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the project to delete.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// 204 on success, or 404 if the project does not exist.
        /// </returns>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var existing = await _projectService.GetByIdAsync(id, cancellationToken);
            if (existing == null)
                return NotFound();

            await _projectService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
    }
}

