using System;
using System.Collections.Generic;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Entities
{
    /// <summary>
    /// EF Core entity representing a project artifact row in the database.
    /// </summary>
    public class ProjectArtifactEntity
    {
        public Guid Id { get; set; }
        public Guid ProjectId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public string Content { get; set; }
        public bool IsSyncedToVector { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Navigation properties
        public ProjectEntity Project { get; set; }
        public ICollection<ArtifactVersionEntity> Versions { get; set; } = new List<ArtifactVersionEntity>();
        public ICollection<TagEntity> Tags { get; set; } = new List<TagEntity>();
    }
}
