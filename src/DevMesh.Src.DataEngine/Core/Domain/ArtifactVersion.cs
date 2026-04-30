using System;

namespace DevMesh.Src.DataEngine.Core.Domain
{
    /// <summary>
    /// Represents a historical snapshot of a <see cref="ProjectArtifact"/>'s content at a point in time.
    /// </summary>
    /// <remarks>
    /// A new <see cref="ArtifactVersion"/> is created automatically each time
    /// <see cref="ProjectArtifact.UpdateContent"/> is called, preserving the previous content.
    /// </remarks>
    public class ArtifactVersion
    {
        /// <summary>
        /// Initializes a new instance of <see cref="ArtifactVersion"/>.
        /// </summary>
        /// <param name="id">The unique identifier of this version record.</param>
        /// <param name="artifactId">The identifier of the owning <see cref="ProjectArtifact"/>.</param>
        /// <param name="versionNumber">The sequential version number (1-based).</param>
        /// <param name="content">The content at this version.</param>
        /// <param name="createdByMemberId">The identifier of the <see cref="Member"/> who made the change.</param>
        public ArtifactVersion(Guid id, Guid artifactId, int versionNumber, string content, Guid createdByMemberId)
        {
            Id = id;
            ArtifactId = artifactId;
            VersionNumber = versionNumber;
            Content = content;
            CreatedByMemberId = createdByMemberId;
            CreatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Gets the unique identifier of this version record.
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Gets the identifier of the <see cref="ProjectArtifact"/> this version belongs to.
        /// </summary>
        public Guid ArtifactId { get; private set; }

        /// <summary>
        /// Gets the sequential version number (1-based) of this snapshot.
        /// </summary>
        public int VersionNumber { get; private set; }

        /// <summary>
        /// Gets the content captured at this version.
        /// </summary>
        public string Content { get; private set; }

        /// <summary>
        /// Gets the identifier of the <see cref="Member"/> who authored this version.
        /// </summary>
        public Guid CreatedByMemberId { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp when this version was created.
        /// </summary>
        public DateTime CreatedAt { get; private set; }
    }
}
