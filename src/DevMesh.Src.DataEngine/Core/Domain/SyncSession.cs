using System;
using System.Collections.Generic;

namespace DevMesh.Src.DataEngine.Core.Domain
{
    /// <summary>
    /// Represents a batch sync operation that pushes <see cref="ProjectArtifact"/> content
    /// from human-readable storage into the vector database.
    /// </summary>
    public class SyncSession
    {
        private readonly List<SyncArtifactResult> _results;

        /// <summary>
        /// Initializes a new instance of <see cref="SyncSession"/>.
        /// </summary>
        /// <param name="id">The unique identifier of this sync session.</param>
        /// <param name="projectId">The identifier of the <see cref="Project"/> being synced.</param>
        /// <param name="triggeredByMemberId">The identifier of the <see cref="Member"/> who triggered the sync.</param>
        public SyncSession(Guid id, Guid projectId, Guid triggeredByMemberId)
        {
            Id = id;
            ProjectId = projectId;
            TriggeredByMemberId = triggeredByMemberId;
            Status = SyncSessionStatus.Pending;
            StartedAt = DateTime.UtcNow;
            CompletedAt = null;
            _results = new List<SyncArtifactResult>();
        }

        /// <summary>
        /// Gets the unique identifier of this sync session.
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Gets the identifier of the <see cref="Project"/> being synced.
        /// </summary>
        public Guid ProjectId { get; private set; }

        /// <summary>
        /// Gets the identifier of the <see cref="Member"/> who triggered this sync.
        /// </summary>
        public Guid TriggeredByMemberId { get; private set; }

        /// <summary>
        /// Gets the current status of this sync session.
        /// </summary>
        public SyncSessionStatus Status { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp when the sync session was started.
        /// </summary>
        public DateTime StartedAt { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp when the sync session completed, or <see langword="null"/> if still running.
        /// </summary>
        public DateTime? CompletedAt { get; private set; }

        /// <summary>
        /// Gets the per-artifact results recorded during this session.
        /// </summary>
        public IReadOnlyList<SyncArtifactResult> Results => _results.AsReadOnly();

        /// <summary>
        /// Transitions the session to <see cref="SyncSessionStatus.InProgress"/>.
        /// </summary>
        public void Start()
        {
            Status = SyncSessionStatus.InProgress;
        }

        /// <summary>
        /// Records the result for a single artifact and appends it to <see cref="Results"/>.
        /// </summary>
        /// <param name="result">The <see cref="SyncArtifactResult"/> to record.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="result"/> is null.</exception>
        public void RecordResult(SyncArtifactResult result)
        {
            if (result == null) throw new ArgumentNullException(nameof(result));
            _results.Add(result);
        }

        /// <summary>
        /// Completes the session, resolving the final <see cref="Status"/> based on recorded results.
        /// </summary>
        public void Complete()
        {
            CompletedAt = DateTime.UtcNow;

            var hasFailures = _results.Exists(r => !r.Success);
            var hasSuccesses = _results.Exists(r => r.Success);

            if (hasFailures && hasSuccesses)
                Status = SyncSessionStatus.PartiallyFailed;
            else if (hasFailures)
                Status = SyncSessionStatus.Failed;
            else
                Status = SyncSessionStatus.Completed;
        }
    }
}
