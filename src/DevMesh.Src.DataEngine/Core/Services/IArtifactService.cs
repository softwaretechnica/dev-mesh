using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DevMesh.Src.DataEngine.Core.Domain;

namespace DevMesh.Src.DataEngine.Core.Services
{
    /// <summary>
    /// Defines the contract for managing project artifacts.
    /// </summary>
    public interface IArtifactService
    {
        /// <summary>
        /// Retrieves a single artifact by its unique identifier.
        /// </summary>
        /// <param name="artifactId">The unique identifier of the artifact.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// The <see cref="ProjectArtifact"/> if found; otherwise <see langword="null"/>.
        /// </returns>
        Task<ProjectArtifact> GetByIdAsync(Guid artifactId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves all artifacts belonging to a given project.
        /// </summary>
        /// <param name="projectId">The identifier of the project.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// A read-only list of <see cref="ProjectArtifact"/> instances for the project.
        /// </returns>
        Task<IReadOnlyList<ProjectArtifact>> GetByProjectAsync(Guid projectId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates a new artifact and adds it to the specified project.
        /// </summary>
        /// <param name="projectId">The identifier of the owning project.</param>
        /// <param name="name">The display name of the artifact.</param>
        /// <param name="description">The description of the artifact.</param>
        /// <param name="type">The <see cref="ArtifactType"/> classifying this artifact.</param>
        /// <param name="content">The initial human-readable content.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>The newly created <see cref="ProjectArtifact"/>.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the project with <paramref name="projectId"/> does not exist.
        /// </exception>
        Task<ProjectArtifact> CreateAsync(Guid projectId, string name, string description, ArtifactType type, string content, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates the display name and description of an existing artifact.
        /// </summary>
        /// <param name="artifactId">The identifier of the artifact to update.</param>
        /// <param name="name">The new display name.</param>
        /// <param name="description">The new description.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// The updated <see cref="ProjectArtifact"/>, or <see langword="null"/> if not found.
        /// </returns>
        Task<ProjectArtifact> UpdateDetailsAsync(Guid artifactId, string name, string description, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates the content of an artifact, snapshotting the previous content as a version.
        /// </summary>
        /// <param name="artifactId">The identifier of the artifact to update.</param>
        /// <param name="content">The new content.</param>
        /// <param name="updatedByMemberId">The identifier of the member making the change.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// The updated <see cref="ProjectArtifact"/>, or <see langword="null"/> if not found.
        /// </returns>
        Task<ProjectArtifact> UpdateContentAsync(Guid artifactId, string content, Guid updatedByMemberId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes an artifact by its unique identifier.
        /// </summary>
        /// <param name="artifactId">The identifier of the artifact to delete.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        Task DeleteAsync(Guid artifactId, CancellationToken cancellationToken = default);
    }
}
