namespace DevMesh.Src.DataEngine.Core.Domain
{
    /// <summary>
    /// Represents the outcome of a <see cref="BuildResult"/>.
    /// </summary>
    public enum BuildStatus
    {
        /// <summary>
        /// The build completed without errors.
        /// </summary>
        Success,

        /// <summary>
        /// The build completed but with warnings or non-critical failures.
        /// </summary>
        PartialSuccess,

        /// <summary>
        /// The build failed.
        /// </summary>
        Failed
    }
}
