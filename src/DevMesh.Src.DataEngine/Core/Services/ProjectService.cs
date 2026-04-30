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
    /// Provides project management operations.
    /// </summary>
    /// <remarks>
    /// This implementation uses an in-memory store as a placeholder until a
    /// persistence layer (e.g. PostgreSQL repository) is wired up.
    /// TODO: Replace the in-memory dictionary with a proper <c>IProjectRepository</c>.
    /// </remarks>
    public class ProjectService : IProjectService
    {
        // TODO: Replace with IProjectRepository once persistence layer is implemented.
        private static readonly Dictionary<Guid, Project> _store = new();

        private readonly ILogger<ProjectService> _logger;

        /// <summary>
        /// Initializes a new instance of <see cref="ProjectService"/>.
        /// </summary>
        /// <param name="logger">Logger for diagnostic output.</param>
        public ProjectService(ILogger<ProjectService> logger)
        {
            _logger = logger;
        }

        /// <inheritdoc/>
        public Task<Project> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            _store.TryGetValue(id, out var project);
            return Task.FromResult(project);
        }

        /// <inheritdoc/>
        public Task<IReadOnlyList<Project>> GetByOrganizationAsync(Guid organizationId, CancellationToken cancellationToken = default)
        {
            IReadOnlyList<Project> results = _store.Values
                .Where(p => p.OrganizationId == organizationId)
                .ToList();
            return Task.FromResult(results);
        }

        /// <inheritdoc/>
        public Task<Project> CreateAsync(Guid organizationId, string name, string description, CancellationToken cancellationToken = default)
        {
            var project = new Project(Guid.NewGuid(), organizationId, name, description);
            _store[project.Id] = project;
            _logger.LogInformation("Created project {ProjectId} '{Name}' under organization {OrganizationId}.", project.Id, project.Name, organizationId);
            return Task.FromResult(project);
        }

        /// <inheritdoc/>
        public Task<Project> UpdateDetailsAsync(Guid id, string name, string description, CancellationToken cancellationToken = default)
        {
            if (!_store.TryGetValue(id, out var project))
                return Task.FromResult<Project>(null);

            project.UpdateDetails(name, description);
            _logger.LogInformation("Updated details for project {ProjectId}.", id);
            return Task.FromResult(project);
        }

        /// <inheritdoc/>
        public Task<Project> ActivateAsync(Guid id, CancellationToken cancellationToken = default)
        {
            if (!_store.TryGetValue(id, out var project))
                return Task.FromResult<Project>(null);

            project.Activate();
            _logger.LogInformation("Activated project {ProjectId}.", id);
            return Task.FromResult(project);
        }

        /// <inheritdoc/>
        public Task<Project> ArchiveAsync(Guid id, CancellationToken cancellationToken = default)
        {
            if (!_store.TryGetValue(id, out var project))
                return Task.FromResult<Project>(null);

            project.Archive();
            _logger.LogInformation("Archived project {ProjectId}.", id);
            return Task.FromResult(project);
        }

        /// <inheritdoc/>
        public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            _store.Remove(id);
            _logger.LogInformation("Deleted project {ProjectId}.", id);
            return Task.CompletedTask;
        }
    }
}
