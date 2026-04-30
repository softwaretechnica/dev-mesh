using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DevMesh.Src.DataEngine.Core.Domain;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Repositories
{
    /// <summary>
    /// Defines persistence operations for <see cref="ProjectArtifact"/> aggregates.
    /// </summary>
    public interface IArtifactRepository
    {
        /// <summary>
        /// Retrieves an artifact by its unique identifier.
        /// </summary>
        Task<ProjectArtifact> GetByIdAsync(Guid artifactId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves all artifacts across all projects.
        /// </summary>
        Task<IReadOnlyList<ProjectArtifact>> GetAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves all artifacts belonging to the specified project.
        /// </summary>
        Task<IReadOnlyList<ProjectArtifact>> GetByProjectAsync(Guid projectId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Persists a new artifact to the store.
        /// </summary>
        Task AddAsync(ProjectArtifact artifact, CancellationToken cancellationToken = default);

        /// <summary>
        /// Persists changes to an existing artifact (including new version snapshots).
        /// </summary>
        Task UpdateAsync(ProjectArtifact artifact, CancellationToken cancellationToken = default);

        /// <summary>
        /// Removes an artifact from the store.
        /// </summary>
        Task DeleteAsync(Guid artifactId, CancellationToken cancellationToken = default);
    }
}
