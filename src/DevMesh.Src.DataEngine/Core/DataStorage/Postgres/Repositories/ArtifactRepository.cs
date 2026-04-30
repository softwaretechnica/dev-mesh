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
    /// EF Core implementation of <see cref="IArtifactRepository"/>.
    /// </summary>
    public class ArtifactRepository : IArtifactRepository
    {
        private readonly DevMeshDbContext _db;

        /// <summary>
        /// Initializes a new instance of <see cref="ArtifactRepository"/>.
        /// </summary>
        /// <param name="db">The EF Core database context.</param>
        public ArtifactRepository(DevMeshDbContext db)
        {
            _db = db;
        }

        /// <inheritdoc/>
        public async Task<ProjectArtifact> GetByIdAsync(Guid artifactId, CancellationToken cancellationToken = default)
        {
            var entity = await _db.ProjectArtifacts
                .Include(a => a.Versions)
                .Include(a => a.Tags)
                .FirstOrDefaultAsync(a => a.Id == artifactId, cancellationToken);

            return entity == null ? null : PostgresMapper.ToDomain(entity);
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyList<ProjectArtifact>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var entities = await _db.ProjectArtifacts
                .Include(a => a.Versions)
                .Include(a => a.Tags)
                .ToListAsync(cancellationToken);

            return entities.Select(PostgresMapper.ToDomain).ToList();
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyList<ProjectArtifact>> GetByProjectAsync(Guid projectId, CancellationToken cancellationToken = default)
        {
            var entities = await _db.ProjectArtifacts
                .Where(a => a.ProjectId == projectId)
                .Include(a => a.Versions)
                .Include(a => a.Tags)
                .ToListAsync(cancellationToken);

            return entities.Select(PostgresMapper.ToDomain).ToList();
        }

        /// <inheritdoc/>
        public async Task AddAsync(ProjectArtifact artifact, CancellationToken cancellationToken = default)
        {
            var entity = PostgresMapper.ToEntity(artifact);
            _db.ProjectArtifacts.Add(entity);
            await _db.SaveChangesAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public async Task UpdateAsync(ProjectArtifact artifact, CancellationToken cancellationToken = default)
        {
            var entity = await _db.ProjectArtifacts
                .Include(a => a.Versions)
                .FirstOrDefaultAsync(a => a.Id == artifact.Id, cancellationToken);

            if (entity == null)
                return;

            PostgresMapper.UpdateEntity(entity, artifact);

            // Persist any new version snapshots that are not yet tracked
            var existingVersionIds = entity.Versions.Select(v => v.Id).ToHashSet();
            foreach (var version in artifact.Versions)
            {
                if (!existingVersionIds.Contains(version.Id))
                    entity.Versions.Add(PostgresMapper.ToEntity(version));
            }

            await _db.SaveChangesAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(Guid artifactId, CancellationToken cancellationToken = default)
        {
            var entity = await _db.ProjectArtifacts.FindAsync(new object[] { artifactId }, cancellationToken);
            if (entity == null)
                return;

            _db.ProjectArtifacts.Remove(entity);
            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}
