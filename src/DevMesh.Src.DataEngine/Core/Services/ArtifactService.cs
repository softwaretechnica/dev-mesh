using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DevMesh.Src.DataEngine.Core.DataStorage.Chroma;
using DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Repositories;
using DevMesh.Src.DataEngine.Core.Domain;
using Microsoft.Extensions.Logging;

namespace DevMesh.Src.DataEngine.Core.Services
{
    /// <summary>
    /// Provides artifact management operations backed by the PostgreSQL repository.
    /// </summary>
    public class ArtifactService : IArtifactService
    {
        private readonly IArtifactRepository _artifactRepository;
        private readonly IProjectRepository _projectRepository;
        private readonly IVectorRepository _vectorRepository;
        private readonly ILogger<ArtifactService> _logger;

        /// <summary>
        /// Initializes a new instance of <see cref="ArtifactService"/>.
        /// </summary>
        /// <param name="artifactRepository">The artifact repository.</param>
        /// <param name="projectRepository">The project repository used to validate parent projects.</param>
        /// <param name="vectorRepository">The vector repository for semantic search indexing.</param>
        /// <param name="logger">Logger for diagnostic output.</param>
        public ArtifactService(IArtifactRepository artifactRepository, IProjectRepository projectRepository, IVectorRepository vectorRepository, ILogger<ArtifactService> logger)
        {
            _artifactRepository = artifactRepository;
            _projectRepository = projectRepository;
            _vectorRepository = vectorRepository;
            _logger = logger;
        }

        /// <inheritdoc/>
        public Task<ProjectArtifact> GetByIdAsync(Guid artifactId, CancellationToken cancellationToken = default)
        {
            return _artifactRepository.GetByIdAsync(artifactId, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<IReadOnlyList<ProjectArtifact>> GetByProjectAsync(Guid projectId, CancellationToken cancellationToken = default)
        {
            return _artifactRepository.GetByProjectAsync(projectId, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<ProjectArtifact> CreateAsync(Guid projectId, string name, string description, ArtifactType type, string content, CancellationToken cancellationToken = default)
        {
            var project = await _projectRepository.GetByIdAsync(projectId, cancellationToken);
            if (project == null)
                throw new InvalidOperationException($"Project '{projectId}' does not exist.");

            var artifact = new ProjectArtifact(Guid.NewGuid(), projectId, name, description, type, content);
            await _artifactRepository.AddAsync(artifact, cancellationToken);
            await _vectorRepository.UpsertArtifactAsync(artifact.Id, content, cancellationToken);

            _logger.LogInformation("Created artifact {ArtifactId} '{Name}' of type {Type} in project {ProjectId}.", artifact.Id, artifact.Name, type, projectId);
            return artifact;
        }

        /// <inheritdoc/>
        public async Task<ProjectArtifact> UpdateDetailsAsync(Guid artifactId, string name, string description, CancellationToken cancellationToken = default)
        {
            var artifact = await _artifactRepository.GetByIdAsync(artifactId, cancellationToken);
            if (artifact == null)
                return null;

            artifact.UpdateDetails(name, description);
            await _artifactRepository.UpdateAsync(artifact, cancellationToken);
            _logger.LogInformation("Updated details for artifact {ArtifactId}.", artifactId);
            return artifact;
        }

        /// <inheritdoc/>
        public async Task<ProjectArtifact> UpdateContentAsync(Guid artifactId, string content, Guid updatedByMemberId, CancellationToken cancellationToken = default)
        {
            var artifact = await _artifactRepository.GetByIdAsync(artifactId, cancellationToken);
            if (artifact == null)
                return null;

            artifact.UpdateContent(content, Guid.NewGuid(), updatedByMemberId);
            await _artifactRepository.UpdateAsync(artifact, cancellationToken);
            await _vectorRepository.UpsertArtifactAsync(artifactId, content, cancellationToken);
            _logger.LogInformation("Updated content for artifact {ArtifactId} by member {MemberId}.", artifactId, updatedByMemberId);
            return artifact;
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(Guid artifactId, CancellationToken cancellationToken = default)
        {
            await _artifactRepository.DeleteAsync(artifactId, cancellationToken);
            await _vectorRepository.DeleteArtifactAsync(artifactId, cancellationToken);
            _logger.LogInformation("Deleted artifact {ArtifactId}.", artifactId);
        }
    }
}
