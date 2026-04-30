using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DevMesh.Src.DataEngine.Core.Domain;

namespace DevMesh.Src.DataEngine.Core.Services
{
    public interface IOrganizationService
    {
        Task<Organization> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Organization>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Organization> CreateAsync(string name, string description, CancellationToken cancellationToken = default);
        Task<Organization> UpdateAsync(Guid id, string name, string description, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
