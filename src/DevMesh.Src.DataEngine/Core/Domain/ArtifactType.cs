namespace DevMesh.Src.DataEngine.Core.Domain
{
    /// <summary>
    /// Classifies the type of a <see cref="ProjectArtifact"/>.
    /// </summary>
    public enum ArtifactType
    {
        /// <summary>
        /// A requirements document produced during the requirements gathering phase.
        /// </summary>
        Requirement,

        /// <summary>
        /// An architectural document such as ADRs, system designs, or diagrams.
        /// </summary>
        ArchitecturalDocument,

        /// <summary>
        /// An implementation plan or set of development steps.
        /// </summary>
        ImplementationPlan,

        /// <summary>
        /// A code fragment, snippet, or generated source file.
        /// </summary>
        CodeFragment,

        /// <summary>
        /// A complete code solution or project output.
        /// </summary>
        Solution,

        /// <summary>
        /// A test specification, test case, or test result.
        /// </summary>
        Test,

        /// <summary>
        /// A best-practices or coding standards reference document.
        /// </summary>
        StandardsDocument,

        /// <summary>
        /// An artifact that does not fit any other category.
        /// </summary>
        Other
    }
}
