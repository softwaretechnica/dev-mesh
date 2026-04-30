using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DevMesh.Src.DataEngine.Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Repositories
{
    public class OrganizationRepository : IOrganizationRepository
    {
        private readonly DevMeshDbContext _db;

        public OrganizationRepository(DevMeshDbContext db)
        {
            _db = db;
        }

        public async Task<Organization> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await _db.Organizations.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
            return entity == null ? null : PostgresMapper.ToDomain(entity);
        }

        public async Task<IReadOnlyList<Organization>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var entities = await _db.Organizations.ToListAsync(cancellationToken);
            return entities.Select(PostgresMapper.ToDomain).ToList();
        }

        public async Task AddAsync(Organization organization, CancellationToken cancellationToken = default)
        {
            var entity = PostgresMapper.ToEntity(organization);
            _db.Organizations.Add(entity);
            await _db.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(Organization organization, CancellationToken cancellationToken = default)
        {
            var entity = await _db.Organizations.FirstOrDefaultAsync(o => o.Id == organization.Id, cancellationToken);
            if (entity == null) return;
            PostgresMapper.UpdateEntity(entity, organization);
            await _db.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await _db.Organizations.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
            if (entity == null) return;
            _db.Organizations.Remove(entity);
            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}
