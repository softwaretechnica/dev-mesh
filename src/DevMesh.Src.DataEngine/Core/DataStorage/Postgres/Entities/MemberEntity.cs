using System;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Entities
{
    /// <summary>
    /// EF Core entity representing a person who can be assigned to projects.
    /// </summary>
    public class MemberEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
