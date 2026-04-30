using System;
using System.ComponentModel.DataAnnotations;

namespace DevMesh.Src.DataEngine.Models.Artifacts
{
    /// <summary>
    /// Request model for creating a new project artifact.
    /// </summary>
    public class CreateArtifactRequest
    {
        /// <summary>
        /// Gets or sets the display name of the artifact.
        /// </summary>
        [Required]
        [MaxLength(300)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets a short description of the artifact's purpose.
        /// </summary>
        [MaxLength(2000)]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the artifact type name (e.g. "Requirement", "CodeFragment").
        /// Must match a value in <c>ArtifactType</c>.
        /// </summary>
        [Required]
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets the human-readable content of the artifact.
        /// </summary>
        [Required]
        public string Content { get; set; }
    }
}
