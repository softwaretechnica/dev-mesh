using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Repositories;
using DevMesh.Src.DataEngine.Core.Domain;
using Microsoft.Extensions.Logging;

namespace DevMesh.Src.DataEngine.Core.Services
{
    /// <summary>
    /// Provides project management operations backed by the PostgreSQL repository.
    /// </summary>
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;
        private readonly ILogger<ProjectService> _logger;

        /// <summary>
        /// Initializes a new instance of <see cref="ProjectService"/>.
        /// </summary>
        /// <param name="projectRepository">The project repository.</param>
        /// <param name="logger">Logger for diagnostic output.</param>
        public ProjectService(IProjectRepository projectRepository, ILogger<ProjectService> logger)
        {
            _projectRepository = projectRepository;
            _logger = logger;
        }

        /// <inheritdoc/>
        public Task<Project> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return _projectRepository.GetByIdAsync(id, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<IReadOnlyList<Project>> GetByOrganizationAsync(Guid organizationId, CancellationToken cancellationToken = default)
        {
            return _projectRepository.GetByOrganizationAsync(organizationId, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<Project> CreateAsync(Guid organizationId, string name, string description, CancellationToken cancellationToken = default)
        {
            var project = new Project(Guid.NewGuid(), organizationId, name, description);
            await _projectRepository.AddAsync(project, cancellationToken);
            _logger.LogInformation("Created project {ProjectId} '{Name}' under organization {OrganizationId}.", project.Id, project.Name, organizationId);
            return project;
        }

        /// <inheritdoc/>
        public async Task<Project> UpdateDetailsAsync(Guid id, string name, string description, CancellationToken cancellationToken = default)
        {
            var project = await _projectRepository.GetByIdAsync(id, cancellationToken);
            if (project == null)
                return null;

            project.UpdateDetails(name, description);
            await _projectRepository.UpdateAsync(project, cancellationToken);
            _logger.LogInformation("Updated details for project {ProjectId}.", id);
            return project;
        }

        /// <inheritdoc/>
        public async Task<Project> ActivateAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var project = await _projectRepository.GetByIdAsync(id, cancellationToken);
            if (project == null)
                return null;

            project.Activate();
            await _projectRepository.UpdateAsync(project, cancellationToken);
            _logger.LogInformation("Activated project {ProjectId}.", id);
            return project;
        }

        /// <inheritdoc/>
        public async Task<Project> ArchiveAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var project = await _projectRepository.GetByIdAsync(id, cancellationToken);
            if (project == null)
                return null;

            project.Archive();
            await _projectRepository.UpdateAsync(project, cancellationToken);
            _logger.LogInformation("Archived project {ProjectId}.", id);
            return project;
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            await _projectRepository.DeleteAsync(id, cancellationToken);
            _logger.LogInformation("Deleted project {ProjectId}.", id);
        }
    }
}
