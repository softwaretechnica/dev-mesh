using DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Postgres.EntityMaps
{
    public class ProjectMemberEntityMap : IEntityTypeConfiguration<ProjectMemberEntity>
    {
        public void Configure(EntityTypeBuilder<ProjectMemberEntity> builder)
        {
            builder.ToTable("project_members");
            builder.HasKey(pm => pm.Id);
            builder.Property(pm => pm.Id).ValueGeneratedNever();
            builder.Property(pm => pm.Role).IsRequired().HasMaxLength(100);
            builder.Property(pm => pm.JoinedAt).IsRequired();

            builder.HasIndex(pm => new { pm.ProjectId, pm.MemberId }).IsUnique();

            builder.HasOne(pm => pm.Project)
                .WithMany(p => p.Members)
                .HasForeignKey(pm => pm.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(pm => pm.Member)
                .WithMany()
                .HasForeignKey(pm => pm.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
