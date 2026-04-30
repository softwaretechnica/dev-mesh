using DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Postgres.EntityMaps
{
    public class ArtifactVersionEntityMap : IEntityTypeConfiguration<ArtifactVersionEntity>
    {
        public void Configure(EntityTypeBuilder<ArtifactVersionEntity> builder)
        {
            builder.ToTable("artifact_versions");
            builder.HasKey(v => v.Id);
            builder.Property(v => v.Id).ValueGeneratedNever();
            builder.Property(v => v.VersionNumber).IsRequired();
            builder.Property(v => v.Content).IsRequired();
            builder.Property(v => v.CreatedByMemberId).IsRequired();
            builder.Property(v => v.CreatedAt).IsRequired();

            builder.HasIndex(v => new { v.ArtifactId, v.VersionNumber }).IsUnique();

            builder.HasOne(v => v.Artifact)
                .WithMany(a => a.Versions)
                .HasForeignKey(v => v.ArtifactId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
