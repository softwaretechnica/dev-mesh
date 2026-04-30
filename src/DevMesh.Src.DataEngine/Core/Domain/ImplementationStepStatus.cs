namespace DevMesh.Src.DataEngine.Core.Domain
{
    /// <summary>
    /// Represents the execution status of an <see cref="ImplementationStep"/>.
    /// </summary>
    public enum ImplementationStepStatus
    {
        /// <summary>
        /// The step has not been started.
        /// </summary>
        Pending,

        /// <summary>
        /// The step is currently being implemented.
        /// </summary>
        InProgress,

        /// <summary>
        /// The step has been completed successfully.
        /// </summary>
        Done,

        /// <summary>
        /// The step was intentionally skipped.
        /// </summary>
        Skipped
    }
}
