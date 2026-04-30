using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DevMesh.Src.DataEngine.Core.Domain;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Repositories
{
    /// <summary>
    /// Defines persistence operations for <see cref="Project"/> aggregates.
    /// </summary>
    public interface IProjectRepository
    {
        /// <summary>
        /// Retrieves a project by its unique identifier.
        /// </summary>
        Task<Project> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves all projects belonging to the specified organization.
        /// </summary>
        Task<IReadOnlyList<Project>> GetByOrganizationAsync(Guid organizationId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Persists a new project to the store.
        /// </summary>
        Task AddAsync(Project project, CancellationToken cancellationToken = default);

        /// <summary>
        /// Persists changes to an existing project.
        /// </summary>
        Task UpdateAsync(Project project, CancellationToken cancellationToken = default);

        /// <summary>
        /// Removes a project from the store.
        /// </summary>
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
