namespace DevMesh.Src.DataEngine.Core.Domain
{
    /// <summary>
    /// Represents the role a <see cref="Member"/> holds within a <see cref="Project"/>.
    /// </summary>
    public enum Role
    {
        /// <summary>
        /// Technical Program Manager — responsible for requirements and coordination.
        /// </summary>
        TPM,

        /// <summary>
        /// Business Analyst — responsible for requirements gathering and documentation.
        /// </summary>
        BusinessAnalyst,

        /// <summary>
        /// Architect — responsible for system design and architectural decisions.
        /// </summary>
        Architect,

        /// <summary>
        /// Developer — responsible for implementation.
        /// </summary>
        Developer,

        /// <summary>
        /// Tester — responsible for quality assurance and testing.
        /// </summary>
        Tester
    }
}
