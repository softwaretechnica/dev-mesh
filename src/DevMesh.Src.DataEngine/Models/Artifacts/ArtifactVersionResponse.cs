using System;

namespace DevMesh.Src.DataEngine.Models.Artifacts
{
    /// <summary>
    /// Response model representing a single historical version of an artifact's content.
    /// </summary>
    public class ArtifactVersionResponse
    {
        /// <summary>
        /// Gets or sets the unique identifier of this version record.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the sequential version number (1-based).
        /// </summary>
        public int VersionNumber { get; set; }

        /// <summary>
        /// Gets or sets the content captured at this version.
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the member who authored this version.
        /// </summary>
        public Guid CreatedByMemberId { get; set; }

        /// <summary>
        /// Gets or sets the UTC timestamp when this version was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
