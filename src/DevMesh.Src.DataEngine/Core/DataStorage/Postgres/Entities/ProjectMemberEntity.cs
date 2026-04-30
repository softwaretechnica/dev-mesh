using System;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Entities
{
    /// <summary>
    /// EF Core entity representing the association of a member with a project under a specific role.
    /// </summary>
    public class ProjectMemberEntity
    {
        public Guid Id { get; set; }
        public Guid ProjectId { get; set; }
        public Guid MemberId { get; set; }
        public string Role { get; set; }
        public DateTime JoinedAt { get; set; }

        // Navigation properties
        public ProjectEntity Project { get; set; }
        public MemberEntity Member { get; set; }
    }
}
