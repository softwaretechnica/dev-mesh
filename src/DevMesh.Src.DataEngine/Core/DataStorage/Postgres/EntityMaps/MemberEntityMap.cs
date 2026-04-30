using DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Postgres.EntityMaps
{
    public class MemberEntityMap : IEntityTypeConfiguration<MemberEntity>
    {
        public void Configure(EntityTypeBuilder<MemberEntity> builder)
        {
            builder.ToTable("members");
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Id).ValueGeneratedNever();
            builder.Property(m => m.Name).IsRequired().HasMaxLength(200);
            builder.Property(m => m.Email).IsRequired().HasMaxLength(320);
            builder.HasIndex(m => m.Email).IsUnique();
            builder.Property(m => m.CreatedAt).IsRequired();
            builder.Property(m => m.UpdatedAt).IsRequired();
        }
    }
}
