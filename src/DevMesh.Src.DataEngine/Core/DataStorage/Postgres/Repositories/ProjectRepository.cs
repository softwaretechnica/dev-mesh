using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DevMesh.Src.DataEngine.Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Repositories
{
    /// <summary>
    /// EF Core implementation of <see cref="IProjectRepository"/>.
    /// </summary>
    public class ProjectRepository : IProjectRepository
    {
        private readonly DevMeshDbContext _db;

        /// <summary>
        /// Initializes a new instance of <see cref="ProjectRepository"/>.
        /// </summary>
        /// <param name="db">The EF Core database context.</param>
        public ProjectRepository(DevMeshDbContext db)
        {
            _db = db;
        }

        /// <inheritdoc/>
        public async Task<Project> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await _db.Projects
                .Include(p => p.Artifacts)
                    .ThenInclude(a => a.Versions)
                .Include(p => p.Members)
                .Include(p => p.Tags)
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

            return entity == null ? null : PostgresMapper.ToDomain(entity);
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyList<Project>> GetByOrganizationAsync(Guid organizationId, CancellationToken cancellationToken = default)
        {
            var entities = await _db.Projects
                .Where(p => p.OrganizationId == organizationId)
                .Include(p => p.Artifacts)
                .Include(p => p.Members)
                .Include(p => p.Tags)
                .ToListAsync(cancellationToken);

            return entities.Select(PostgresMapper.ToDomain).ToList();
        }

        /// <inheritdoc/>
        public async Task AddAsync(Project project, CancellationToken cancellationToken = default)
        {
            var entity = PostgresMapper.ToEntity(project);
            _db.Projects.Add(entity);
            await _db.SaveChangesAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public async Task UpdateAsync(Project project, CancellationToken cancellationToken = default)
        {
            var entity = await _db.Projects.FindAsync(new object[] { project.Id }, cancellationToken);
            if (entity == null)
                return;

            PostgresMapper.UpdateEntity(entity, project);
            await _db.SaveChangesAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await _db.Projects.FindAsync(new object[] { id }, cancellationToken);
            if (entity == null)
                return;

            _db.Projects.Remove(entity);
            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}
