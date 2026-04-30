using System;

namespace DevMesh.Src.DataEngine.Core.Domain
{
    /// <summary>
    /// Associates a <see cref="Member"/> with a <see cref="Project"/> under a specific <see cref="Domain.Role"/>.
    /// </summary>
    public class ProjectMember
    {
        /// <summary>
        /// Initializes a new instance of <see cref="ProjectMember"/>.
        /// </summary>
        /// <param name="id">The unique identifier of this membership record.</param>
        /// <param name="projectId">The identifier of the <see cref="Project"/>.</param>
        /// <param name="memberId">The identifier of the <see cref="Member"/>.</param>
        /// <param name="role">The <see cref="Domain.Role"/> the member holds in the project.</param>
        public ProjectMember(Guid id, Guid projectId, Guid memberId, Role role)
        {
            Id = id;
            ProjectId = projectId;
            MemberId = memberId;
            Role = role;
            JoinedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Gets the unique identifier of this membership record.
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Gets the identifier of the associated <see cref="Project"/>.
        /// </summary>
        public Guid ProjectId { get; private set; }

        /// <summary>
        /// Gets the identifier of the associated <see cref="Member"/>.
        /// </summary>
        public Guid MemberId { get; private set; }

        /// <summary>
        /// Gets the role the member holds in the project.
        /// </summary>
        public Role Role { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp when the member joined the project.
        /// </summary>
        public DateTime JoinedAt { get; private set; }

        /// <summary>
        /// Changes the role of the member within the project.
        /// </summary>
        /// <param name="role">The new role to assign.</param>
        public void ChangeRole(Role role)
        {
            Role = role;
        }
    }
}
