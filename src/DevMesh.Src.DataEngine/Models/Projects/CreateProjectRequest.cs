using System;
using System.ComponentModel.DataAnnotations;

namespace DevMesh.Src.DataEngine.Models.Projects
{
    /// <summary>
    /// Request model for creating a new project.
    /// </summary>
    public class CreateProjectRequest
    {
        /// <summary>
        /// Gets or sets the identifier of the organization that will own the project.
        /// </summary>
        [Required]
        public Guid OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the display name of the project.
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the description of the project's purpose.
        /// </summary>
        [MaxLength(2000)]
        public string Description { get; set; }
    }
}
