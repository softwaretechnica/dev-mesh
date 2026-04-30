using System;
using System.Collections.Generic;

namespace DevMesh.Src.DataEngine.Models.Artifacts
{
    /// <summary>
    /// Response model representing the full details of a project artifact.
    /// </summary>
    public class ArtifactResponse
    {
        /// <summary>
        /// Gets or sets the unique identifier of the artifact.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the project that owns this artifact.
        /// </summary>
        public Guid ProjectId { get; set; }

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
        /// Gets or sets the human-readable content of the artifact.
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current content has been
        /// synced to the vector database.
        /// </summary>
        public bool IsSyncedToVector { get; set; }

        /// <summary>
        /// Gets or sets the UTC timestamp when the artifact was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the UTC timestamp of the last update to the artifact.
        /// </summary>
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets the number of saved versions of this artifact.
        /// </summary>
        public int VersionCount { get; set; }

        /// <summary>
        /// Gets or sets the tags applied to this artifact.
        /// </summary>
        public List<string> Tags { get; set; }
    }
}
