using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Repositories;
using DevMesh.Src.DataEngine.Core.Domain;
using Microsoft.Extensions.Logging;

namespace DevMesh.Src.DataEngine.Core.Services
{
    public class OrganizationService : IOrganizationService
    {
        private readonly IOrganizationRepository _repository;
        private readonly ILogger<OrganizationService> _logger;

        public OrganizationService(IOrganizationRepository repository, ILogger<OrganizationService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public Task<Organization> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return _repository.GetByIdAsync(id, cancellationToken);
        }

        public Task<IReadOnlyList<Organization>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return _repository.GetAllAsync(cancellationToken);
        }

        public async Task<Organization> CreateAsync(string name, string description, CancellationToken cancellationToken = default)
        {
            var org = new Organization(Guid.NewGuid(), name, description);
            await _repository.AddAsync(org, cancellationToken);
            _logger.LogInformation("Created organization {OrganizationId} '{Name}'.", org.Id, org.Name);
            return org;
        }

        public async Task<Organization> UpdateAsync(Guid id, string name, string description, CancellationToken cancellationToken = default)
        {
            var org = await _repository.GetByIdAsync(id, cancellationToken);
            if (org == null) return null;

            org.UpdateDetails(name, description);
            await _repository.UpdateAsync(org, cancellationToken);
            _logger.LogInformation("Updated organization {OrganizationId}.", id);
            return org;
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            await _repository.DeleteAsync(id, cancellationToken);
            _logger.LogInformation("Deleted organization {OrganizationId}.", id);
        }
    }
}
