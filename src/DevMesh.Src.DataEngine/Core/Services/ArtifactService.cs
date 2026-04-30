using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DevMesh.Src.DataEngine.Core.Domain;
using Microsoft.Extensions.Logging;

namespace DevMesh.Src.DataEngine.Core.Services
{
    /// <summary>
    /// Provides artifact management operations for projects.
    /// </summary>
    /// <remarks>
    /// This implementation uses an in-memory store as a placeholder until a
    /// persistence layer (e.g. PostgreSQL repository) is wired up.
    /// TODO: Replace the in-memory dictionaries with proper repository abstractions.
    /// </remarks>
    public class ArtifactService : IArtifactService
    {
        // TODO: Replace with IArtifactRepository once persistence layer is implemented.
        private static readonly Dictionary<Guid, ProjectArtifact> _artifactStore = new();

        // TODO: Replace with IProjectRepository once persistence layer is implemented.
        private static readonly Dictionary<Guid, Project> _projectStore = new();

        private readonly IProjectService _projectService;
        private readonly ILogger<ArtifactService> _logger;

        /// <summary>
        /// Initializes a new instance of <see cref="ArtifactService"/>.
        /// </summary>
        /// <param name="projectService">The project service used to resolve and update parent projects.</param>
        /// <param name="logger">Logger for diagnostic output.</param>
        public ArtifactService(IProjectService projectService, ILogger<ArtifactService> logger)
        {
            _projectService = projectService;
            _logger = logger;
        }

        /// <inheritdoc/>
        public Task<ProjectArtifact> GetByIdAsync(Guid artifactId, CancellationToken cancellationToken = default)
        {
            _artifactStore.TryGetValue(artifactId, out var artifact);
            return Task.FromResult(artifact);
        }

        /// <inheritdoc/>
        public Task<IReadOnlyList<ProjectArtifact>> GetByProjectAsync(Guid projectId, CancellationToken cancellationToken = default)
        {
            IReadOnlyList<ProjectArtifact> results = _artifactStore.Values
                .Where(a => a.ProjectId == projectId)
                .ToList();
            return Task.FromResult(results);
        }

        /// <inheritdoc/>
        public async Task<ProjectArtifact> CreateAsync(Guid projectId, string name, string description, ArtifactType type, string content, CancellationToken cancellationToken = default)
        {
            var project = await _projectService.GetByIdAsync(projectId, cancellationToken);
            if (project == null)
                throw new InvalidOperationException($"Project '{projectId}' does not exist.");

            var artifact = new ProjectArtifact(Guid.NewGuid(), projectId, name, description, type, content);
            _artifactStore[artifact.Id] = artifact;

            project.AddArtifact(artifact);

            _logger.LogInformation("Created artifact {ArtifactId} '{Name}' of type {Type} in project {ProjectId}.", artifact.Id, artifact.Name, type, projectId);
            return artifact;
        }

        /// <inheritdoc/>
        public Task<ProjectArtifact> UpdateDetailsAsync(Guid artifactId, string name, string description, CancellationToken cancellationToken = default)
        {
            if (!_artifactStore.TryGetValue(artifactId, out var artifact))
                return Task.FromResult<ProjectArtifact>(null);

            artifact.UpdateDetails(name, description);
            _logger.LogInformation("Updated details for artifact {ArtifactId}.", artifactId);
            return Task.FromResult(artifact);
        }

        /// <inheritdoc/>
        public Task<ProjectArtifact> UpdateContentAsync(Guid artifactId, string content, Guid updatedByMemberId, CancellationToken cancellationToken = default)
        {
            if (!_artifactStore.TryGetValue(artifactId, out var artifact))
                return Task.FromResult<ProjectArtifact>(null);

            artifact.UpdateContent(content, Guid.NewGuid(), updatedByMemberId);
            _logger.LogInformation("Updated content for artifact {ArtifactId} by member {MemberId}.", artifactId, updatedByMemberId);
            return Task.FromResult(artifact);
        }

        /// <inheritdoc/>
        public Task DeleteAsync(Guid artifactId, CancellationToken cancellationToken = default)
        {
            _artifactStore.Remove(artifactId);
            _logger.LogInformation("Deleted artifact {ArtifactId}.", artifactId);
            return Task.CompletedTask;
        }
    }
}
