using DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Postgres.EntityMaps
{
    public class ProjectArtifactEntityMap : IEntityTypeConfiguration<ProjectArtifactEntity>
    {
        public void Configure(EntityTypeBuilder<ProjectArtifactEntity> builder)
        {
            builder.ToTable("project_artifacts");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id).ValueGeneratedNever();
            builder.Property(a => a.Name).IsRequired().HasMaxLength(200);
            builder.Property(a => a.Description).HasMaxLength(2000);
            builder.Property(a => a.Type).IsRequired().HasMaxLength(50);
            builder.Property(a => a.Content).IsRequired();
            builder.Property(a => a.IsSyncedToVector).IsRequired();
            builder.Property(a => a.CreatedAt).IsRequired();
            builder.Property(a => a.UpdatedAt).IsRequired();

            builder.HasOne(a => a.Project)
                .WithMany(p => p.Artifacts)
                .HasForeignKey(a => a.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(a => a.Tags)
                .WithMany()
                .UsingEntity(j => j.ToTable("artifact_tags"));
        }
    }
}
