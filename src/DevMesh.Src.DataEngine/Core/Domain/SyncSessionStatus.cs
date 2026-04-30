namespace DevMesh.Src.DataEngine.Core.Domain
{
    /// <summary>
    /// Represents the execution status of a <see cref="SyncSession"/>.
    /// </summary>
    public enum SyncSessionStatus
    {
        /// <summary>
        /// The sync session has been queued but not yet started.
        /// </summary>
        Pending,

        /// <summary>
        /// The sync session is currently running.
        /// </summary>
        InProgress,

        /// <summary>
        /// All artifacts were synced successfully.
        /// </summary>
        Completed,

        /// <summary>
        /// The sync session finished but one or more artifacts failed to sync.
        /// </summary>
        PartiallyFailed,

        /// <summary>
        /// The sync session failed entirely.
        /// </summary>
        Failed
    }
}
