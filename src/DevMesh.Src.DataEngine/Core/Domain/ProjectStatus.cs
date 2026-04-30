namespace DevMesh.Src.DataEngine.Core.Domain
{
    /// <summary>
    /// Represents the lifecycle status of a <see cref="Project"/>.
    /// </summary>
    public enum ProjectStatus
    {
        /// <summary>
        /// The project has been created but work has not yet started.
        /// </summary>
        Draft,

        /// <summary>

        /// The project is actively being worked on.

        /// </summary>
        Active,

        /// <summary>

        /// The project has been completed or is no longer active.

        /// </summary>
        Archived
    }
}
