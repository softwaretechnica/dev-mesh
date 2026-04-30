using System;
using System.ComponentModel.DataAnnotations;

namespace DevMesh.Src.DataEngine.Models.Artifacts
{
    /// <summary>
    /// Request model for updating the content of an existing artifact.
    /// Snapshots the previous content as a version before applying the change.
    /// </summary>
    public class UpdateArtifactContentRequest
    {
        /// <summary>
        /// Gets or sets the new content to set on the artifact.
        /// </summary>
        [Required]
        public string Content { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the member making the change.
        /// Used to record authorship on the resulting <c>ArtifactVersion</c>.
        /// </summary>
        [Required]
        public Guid UpdatedByMemberId { get; set; }
    }
}
