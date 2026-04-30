using DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Entities;
using DevMesh.Src.DataEngine.Core.DataStorage.Postgres.EntityMaps;
using Microsoft.EntityFrameworkCore;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Postgres
{
    /// <summary>
    /// EF Core DbContext for DevMesh's relational data store (PostgreSQL).
    /// </summary>
    public class DevMeshDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of <see cref="DevMeshDbContext"/>.
        /// </summary>
        /// <param name="options">The EF Core options configured by the DI container.</param>
        public DevMeshDbContext(DbContextOptions<DevMeshDbContext> options) : base(options)
        {
        }

        public DbSet<OrganizationEntity> Organizations { get; set; }
        public DbSet<ProjectEntity> Projects { get; set; }
        public DbSet<ProjectArtifactEntity> ProjectArtifacts { get; set; }
        public DbSet<ArtifactVersionEntity> ArtifactVersions { get; set; }
        public DbSet<MemberEntity> Members { get; set; }
        public DbSet<ProjectMemberEntity> ProjectMembers { get; set; }
        public DbSet<TagEntity> Tags { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new OrganizationEntityMap());
            modelBuilder.ApplyConfiguration(new ProjectEntityMap());
            modelBuilder.ApplyConfiguration(new ProjectArtifactEntityMap());
            modelBuilder.ApplyConfiguration(new ArtifactVersionEntityMap());
            modelBuilder.ApplyConfiguration(new MemberEntityMap());
            modelBuilder.ApplyConfiguration(new ProjectMemberEntityMap());
            modelBuilder.ApplyConfiguration(new TagEntityMap());

            base.OnModelCreating(modelBuilder);
        }
    }
}
