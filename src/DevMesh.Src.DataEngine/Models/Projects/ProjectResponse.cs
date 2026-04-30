using System;

namespace DevMesh.Src.DataEngine.Models.Projects
{
    /// <summary>
    /// Response model representing the full details of a project.
    /// </summary>
    public class ProjectResponse
    {
        /// <summary>
        /// Gets or sets the unique identifier of the project.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the organization that owns the project.
        /// </summary>
        public Guid OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the display name of the project.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the description of the project.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the current lifecycle status of the project.
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the UTC timestamp when the project was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the UTC timestamp of the last update to the project.
        /// </summary>
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets the number of artifacts associated with the project.
        /// </summary>
        public int ArtifactCount { get; set; }

        /// <summary>
        /// Gets or sets the number of members assigned to the project.
        /// </summary>
        public int MemberCount { get; set; }

        /// <summary>
        /// Gets or sets the number of implementation steps in the project's plan.
        /// </summary>
        public int ImplementationStepCount { get; set; }
    }
}
