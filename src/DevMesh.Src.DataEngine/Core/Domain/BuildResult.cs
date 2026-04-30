using System;

namespace DevMesh.Src.DataEngine.Core.Domain
{
    /// <summary>
    /// Represents the result of a CI build triggered for a <see cref="Project"/>.
    /// </summary>
    public class BuildResult
    {
        /// <summary>
        /// Initializes a new instance of <see cref="BuildResult"/>.
        /// </summary>
        /// <param name="id">The unique identifier of this build result.</param>
        /// <param name="projectId">The identifier of the <see cref="Project"/> that was built.</param>
        /// <param name="triggeredByMemberId">The identifier of the <see cref="Member"/> who triggered the build.</param>
        /// <param name="status">The outcome of the build.</param>
        /// <param name="log">The raw build log output.</param>
        public BuildResult(Guid id, Guid projectId, Guid triggeredByMemberId, BuildStatus status, string log)
        {
            Id = id;
            ProjectId = projectId;
            TriggeredByMemberId = triggeredByMemberId;
            Status = status;
            Log = log;
            StartedAt = DateTime.UtcNow;
            CompletedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Gets the unique identifier of this build result.
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Gets the identifier of the <see cref="Project"/> that was built.
        /// </summary>
        public Guid ProjectId { get; private set; }

        /// <summary>
        /// Gets the identifier of the <see cref="Member"/> who triggered the build.
        /// </summary>
        public Guid TriggeredByMemberId { get; private set; }

        /// <summary>
        /// Gets the outcome status of the build.
        /// </summary>
        public BuildStatus Status { get; private set; }

        /// <summary>
        /// Gets the raw build log output.
        /// </summary>
        public string Log { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp when the build was started.
        /// </summary>
        public DateTime StartedAt { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp when the build completed.
        /// </summary>
        public DateTime CompletedAt { get; private set; }
    }
}
