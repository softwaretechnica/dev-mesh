using System;
using System.Collections.Generic;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Entities
{
    /// <summary>
    /// EF Core entity representing an organization row in the database.
    /// </summary>
    public class OrganizationEntity
    {
        public Guid Id { get; set; }
        public Guid? ParentOrganizationId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Navigation properties
        public OrganizationEntity ParentOrganization { get; set; }
        public ICollection<OrganizationEntity> ChildOrganizations { get; set; } = new List<OrganizationEntity>();
        public ICollection<ProjectEntity> Projects { get; set; } = new List<ProjectEntity>();
    }
}
