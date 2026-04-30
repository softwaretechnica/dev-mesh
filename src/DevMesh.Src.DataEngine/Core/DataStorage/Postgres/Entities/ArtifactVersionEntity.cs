using System;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Entities
{
    /// <summary>
    /// EF Core entity representing a historical content snapshot of an artifact.
    /// </summary>
    public class ArtifactVersionEntity
    {
        public Guid Id { get; set; }
        public Guid ArtifactId { get; set; }
        public int VersionNumber { get; set; }
        public string Content { get; set; }
        public Guid CreatedByMemberId { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public ProjectArtifactEntity Artifact { get; set; }
    }
}
