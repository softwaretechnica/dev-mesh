using System;

namespace DevMesh.Src.DataEngine.Core.Domain
{
    /// <summary>
    /// Records the sync outcome for a single <see cref="ProjectArtifact"/> within a <see cref="SyncSession"/>.
    /// </summary>
    public class SyncArtifactResult
    {
        /// <summary>
        /// Initializes a successful <see cref="SyncArtifactResult"/>.
        /// </summary>
        /// <param name="artifactId">The identifier of the artifact that was synced.</param>
        public SyncArtifactResult(Guid artifactId)
        {
            ArtifactId = artifactId;
            Success = true;
            ErrorMessage = null;
            SyncedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Initializes a failed <see cref="SyncArtifactResult"/>.
        /// </summary>
        /// <param name="artifactId">The identifier of the artifact that failed to sync.</param>
        /// <param name="errorMessage">The error message describing why the sync failed.</param>
        public SyncArtifactResult(Guid artifactId, string errorMessage)
        {
            ArtifactId = artifactId;
            Success = false;
            ErrorMessage = errorMessage;
            SyncedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Gets the identifier of the artifact this result relates to.
        /// </summary>
        public Guid ArtifactId { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the artifact was synced successfully.
        /// </summary>
        public bool Success { get; private set; }

        /// <summary>
        /// Gets the error message when <see cref="Success"/> is <see langword="false"/>; otherwise <see langword="null"/>.
        /// </summary>
        public string ErrorMessage { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp when the sync attempt was made.
        /// </summary>
        public DateTime SyncedAt { get; private set; }
    }
}
