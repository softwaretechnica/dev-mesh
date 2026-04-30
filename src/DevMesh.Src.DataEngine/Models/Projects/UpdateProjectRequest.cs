using System.ComponentModel.DataAnnotations;

namespace DevMesh.Src.DataEngine.Models.Projects
{
    /// <summary>
    /// Request model for updating the details of an existing project.
    /// </summary>
    public class UpdateProjectRequest
    {
        /// <summary>
        /// Gets or sets the new display name of the project.
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the new description of the project.
        /// </summary>
        [MaxLength(2000)]
        public string Description { get; set; }
    }
}
