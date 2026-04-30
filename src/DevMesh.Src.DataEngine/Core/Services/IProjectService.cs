using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DevMesh.Src.DataEngine.Core.Domain;

namespace DevMesh.Src.DataEngine.Core.Services
{
    /// <summary>
    /// Defines the contract for project management operations.
    /// </summary>
    public interface IProjectService
    {
        /// <summary>
        /// Retrieves a project by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the project.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// The <see cref="Project"/> if found; otherwise <see langword="null"/>.
        /// </returns>
        Task<Project> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves all projects belonging to a given organization.
        /// </summary>
        /// <param name="organizationId">The identifier of the organization.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// A read-only list of <see cref="Project"/> instances for the organization.
        /// </returns>
        Task<IReadOnlyList<Project>> GetByOrganizationAsync(Guid organizationId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates a new project under the specified organization.
        /// </summary>
        /// <param name="organizationId">The identifier of the owning organization.</param>
        /// <param name="name">The display name of the project.</param>
        /// <param name="description">The description of the project.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>The newly created <see cref="Project"/>.</returns>
        Task<Project> CreateAsync(Guid organizationId, string name, string description, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates the display name and description of an existing project.
        /// </summary>
        /// <param name="id">The identifier of the project to update.</param>
        /// <param name="name">The new display name.</param>
        /// <param name="description">The new description.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// The updated <see cref="Project"/>, or <see langword="null"/> if not found.
        /// </returns>
        Task<Project> UpdateDetailsAsync(Guid id, string name, string description, CancellationToken cancellationToken = default);

        /// <summary>
        /// Transitions a project to the <see cref="ProjectStatus.Active"/> status.
        /// </summary>
        /// <param name="id">The identifier of the project to activate.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// The updated <see cref="Project"/>, or <see langword="null"/> if not found.
        /// </returns>
        Task<Project> ActivateAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Transitions a project to the <see cref="ProjectStatus.Archived"/> status.
        /// </summary>
        /// <param name="id">The identifier of the project to archive.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// The updated <see cref="Project"/>, or <see langword="null"/> if not found.
        /// </returns>
        Task<Project> ArchiveAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes a project by its unique identifier.
        /// </summary>
        /// <param name="id">The identifier of the project to delete.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
