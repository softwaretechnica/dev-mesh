using System;
using System.Collections.Generic;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Entities
{
    /// <summary>
    /// EF Core entity representing a project row in the database.
    /// </summary>
    public class ProjectEntity
    {
        public Guid Id { get; set; }
        public Guid OrganizationId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Navigation properties
        public OrganizationEntity Organization { get; set; }
        public ICollection<ProjectArtifactEntity> Artifacts { get; set; } = new List<ProjectArtifactEntity>();
        public ICollection<ProjectMemberEntity> Members { get; set; } = new List<ProjectMemberEntity>();
        public ICollection<TagEntity> Tags { get; set; } = new List<TagEntity>();
    }
}
