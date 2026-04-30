using System;

namespace DevMesh.Src.DataEngine.Models.Artifacts
{
    /// <summary>
    /// Lightweight response model for listing artifacts within a project.
    /// </summary>
    public class ArtifactSummaryResponse
    {
        /// <summary>
        /// Gets or sets the unique identifier of the artifact.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the display name of the artifact.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the description of the artifact.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the artifact type (e.g. "Requirement", "CodeFragment").
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current content has been
        /// synced to the vector database.
        /// </summary>
        public bool IsSyncedToVector { get; set; }

        /// <summary>
        /// Gets or sets the UTC timestamp of the last update to the artifact.
        /// </summary>
        public DateTime UpdatedAt { get; set; }
    }
}
