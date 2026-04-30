using System.ComponentModel.DataAnnotations;

namespace DevMesh.Src.DataEngine.Models.Artifacts
{
    /// <summary>
    /// Request model for updating the details (name and description) of an existing artifact.
    /// </summary>
    public class UpdateArtifactDetailsRequest
    {
        /// <summary>
        /// Gets or sets the new display name of the artifact.
        /// </summary>
        [Required]
        [MaxLength(300)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the new description of the artifact.
        /// </summary>
        [MaxLength(2000)]
        public string Description { get; set; }
    }
}
