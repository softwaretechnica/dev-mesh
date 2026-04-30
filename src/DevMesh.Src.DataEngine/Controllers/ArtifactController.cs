using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DevMesh.Src.DataEngine.Core.Domain;
using DevMesh.Src.DataEngine.Core.Services;
using DevMesh.Src.DataEngine.Mappers;
using DevMesh.Src.DataEngine.Models.Artifacts;
using Microsoft.AspNetCore.Mvc;

namespace DevMesh.Src.DataEngine.Controllers
{
    /// <summary>
    /// Exposes artifact management endpoints scoped to a project.
    /// </summary>
    [Route("api/projects/{projectId:guid}/artifacts")]
    [ApiController]
    public class ArtifactController : ControllerBase
    {
        private readonly IArtifactService _artifactService;

        /// <summary>
        /// Initializes a new instance of <see cref="ArtifactController"/>.
        /// </summary>
        /// <param name="artifactService">The artifact service.</param>
        public ArtifactController(IArtifactService artifactService)
        {
            _artifactService = artifactService;
        }

        /// <summary>
        /// Retrieves all artifacts belonging to a project.
        /// </summary>
        /// <param name="projectId">The identifier of the project.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// 200 with a list of <see cref="ArtifactSummaryResponse"/>.
        /// </returns>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<ArtifactSummaryResponse>), 200)]
        public async Task<IActionResult> GetByProject(Guid projectId, CancellationToken cancellationToken)
        {
            var artifacts = await _artifactService.GetByProjectAsync(projectId, cancellationToken);
            return Ok(artifacts.Select(ArtifactMapper.ToSummaryResponse).ToList());
        }

        /// <summary>
        /// Retrieves a single artifact by its unique identifier.
        /// </summary>
        /// <param name="projectId">The identifier of the project.</param>
        /// <param name="artifactId">The unique identifier of the artifact.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// 200 with an <see cref="ArtifactResponse"/>, or 404 if not found.
        /// </returns>
        [HttpGet("{artifactId:guid}")]
        [ProducesResponseType(typeof(ArtifactResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(Guid projectId, Guid artifactId, CancellationToken cancellationToken)
        {
            var artifact = await _artifactService.GetByIdAsync(artifactId, cancellationToken);
            if (artifact == null || artifact.ProjectId != projectId)
                return NotFound();

            return Ok(ArtifactMapper.ToResponse(artifact));
        }

        /// <summary>
        /// Retrieves the full version history of an artifact.
        /// </summary>
        /// <param name="projectId">The identifier of the project.</param>
        /// <param name="artifactId">The unique identifier of the artifact.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// 200 with a list of <see cref="ArtifactVersionResponse"/>, or 404 if the artifact is not found.
        /// </returns>
        [HttpGet("{artifactId:guid}/versions")]
        [ProducesResponseType(typeof(IReadOnlyList<ArtifactVersionResponse>), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetVersions(Guid projectId, Guid artifactId, CancellationToken cancellationToken)
        {
            var artifact = await _artifactService.GetByIdAsync(artifactId, cancellationToken);
            if (artifact == null || artifact.ProjectId != projectId)
                return NotFound();

            return Ok(artifact.Versions.Select(ArtifactMapper.ToVersionResponse).ToList());
        }

        /// <summary>
        /// Creates a new artifact in the specified project.
        /// </summary>
        /// <param name="projectId">The identifier of the project.</param>
        /// <param name="request">The artifact creation request.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// 201 with the created <see cref="ArtifactResponse"/>, 400 if the request is invalid,
        /// or 422 if the artifact type string does not match a known <see cref="ArtifactType"/>.
        /// </returns>
        [HttpPost]
        [ProducesResponseType(typeof(ArtifactResponse), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(422)]
        public async Task<IActionResult> Create(Guid projectId, [FromBody] CreateArtifactRequest request, CancellationToken cancellationToken)
        {
            if (!Enum.TryParse<ArtifactType>(request.Type, ignoreCase: true, out var artifactType))
                return UnprocessableEntity($"Unknown artifact type '{request.Type}'.");

            ProjectArtifact artifact;
            try
            {
                artifact = await _artifactService.CreateAsync(projectId, request.Name, request.Description, artifactType, request.Content, cancellationToken);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }

            var response = ArtifactMapper.ToResponse(artifact);
            return CreatedAtAction(nameof(GetById), new { projectId, artifactId = artifact.Id }, response);
        }

        /// <summary>
        /// Updates the display name and description of an existing artifact.
        /// </summary>
        /// <param name="projectId">The identifier of the project.</param>
        /// <param name="artifactId">The unique identifier of the artifact to update.</param>
        /// <param name="request">The update request.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// 200 with the updated <see cref="ArtifactResponse"/>, or 404 if not found.
        /// </returns>
        [HttpPut("{artifactId:guid}")]
        [ProducesResponseType(typeof(ArtifactResponse), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateDetails(Guid projectId, Guid artifactId, [FromBody] UpdateArtifactDetailsRequest request, CancellationToken cancellationToken)
        {
            var artifact = await _artifactService.UpdateDetailsAsync(artifactId, request.Name, request.Description, cancellationToken);
            if (artifact == null || artifact.ProjectId != projectId)
                return NotFound();

            return Ok(ArtifactMapper.ToResponse(artifact));
        }

        /// <summary>
        /// Updates the content of an existing artifact, snapshotting the previous content as a version.
        /// </summary>
        /// <param name="projectId">The identifier of the project.</param>
        /// <param name="artifactId">The unique identifier of the artifact to update.</param>
        /// <param name="request">The content update request.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// 200 with the updated <see cref="ArtifactResponse"/>, or 404 if not found.
        /// </returns>
        [HttpPut("{artifactId:guid}/content")]
        [ProducesResponseType(typeof(ArtifactResponse), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateContent(Guid projectId, Guid artifactId, [FromBody] UpdateArtifactContentRequest request, CancellationToken cancellationToken)
        {
            var artifact = await _artifactService.UpdateContentAsync(artifactId, request.Content, request.UpdatedByMemberId, cancellationToken);
            if (artifact == null || artifact.ProjectId != projectId)
                return NotFound();

            return Ok(ArtifactMapper.ToResponse(artifact));
        }

        /// <summary>
        /// Deletes an artifact by its unique identifier.
        /// </summary>
        /// <param name="projectId">The identifier of the project.</param>
        /// <param name="artifactId">The unique identifier of the artifact to delete.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// 204 on success, or 404 if the artifact is not found.
        /// </returns>
        [HttpDelete("{artifactId:guid}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(Guid projectId, Guid artifactId, CancellationToken cancellationToken)
        {
            var existing = await _artifactService.GetByIdAsync(artifactId, cancellationToken);
            if (existing == null || existing.ProjectId != projectId)
                return NotFound();

            await _artifactService.DeleteAsync(artifactId, cancellationToken);
            return NoContent();
        }
    }
}
