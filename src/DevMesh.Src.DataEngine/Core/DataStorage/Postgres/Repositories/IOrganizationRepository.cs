using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DevMesh.Src.DataEngine.Core.Domain;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Repositories
{
    public interface IOrganizationRepository
    {
        Task<Organization> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Organization>> GetAllAsync(CancellationToken cancellationToken = default);
        Task AddAsync(Organization organization, CancellationToken cancellationToken = default);
        Task UpdateAsync(Organization organization, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
