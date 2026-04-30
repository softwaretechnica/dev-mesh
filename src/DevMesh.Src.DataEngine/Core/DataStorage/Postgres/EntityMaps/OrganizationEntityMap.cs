using DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Postgres.EntityMaps
{
    public class OrganizationEntityMap : IEntityTypeConfiguration<OrganizationEntity>
    {
        public void Configure(EntityTypeBuilder<OrganizationEntity> builder)
        {
            builder.ToTable("organizations");
            builder.HasKey(o => o.Id);
            builder.Property(o => o.Id).ValueGeneratedNever();
            builder.Property(o => o.Name).IsRequired().HasMaxLength(200);
            builder.Property(o => o.Description).HasMaxLength(2000);
            builder.Property(o => o.CreatedAt).IsRequired();
            builder.Property(o => o.UpdatedAt).IsRequired();

            builder.HasOne(o => o.ParentOrganization)
                .WithMany(o => o.ChildOrganizations)
                .HasForeignKey(o => o.ParentOrganizationId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
