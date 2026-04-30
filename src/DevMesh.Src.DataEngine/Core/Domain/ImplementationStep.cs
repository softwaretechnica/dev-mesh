using System;

namespace DevMesh.Src.DataEngine.Core.Domain
{
    /// <summary>
    /// Represents a single step in the implementation plan produced during the design phase.
    /// </summary>
    /// <remarks>
    /// Steps are ordered by <see cref="Order"/> and may be AI-generated or manually authored.
    /// They bridge the design phase output into actionable tasks for IDE injection in the implementation phase.
    /// </remarks>
    public class ImplementationStep
    {
        /// <summary>
        /// Initializes a new instance of <see cref="ImplementationStep"/>.
        /// </summary>
        /// <param name="id">The unique identifier of the step.</param>
        /// <param name="projectId">The identifier of the owning <see cref="Project"/>.</param>
        /// <param name="order">The 1-based position of this step within the plan.</param>
        /// <param name="title">A short title for the step.</param>
        /// <param name="description">A detailed description of what must be implemented.</param>
        /// <param name="isAiGenerated">
        /// <see langword="true"/> if this step was produced by AI; <see langword="false"/> if manually authored.
        /// </param>
        /// <param name="sourceArtifactId">
        /// The identifier of the <see cref="ProjectArtifact"/> that produced this step, or <see langword="null"/>
        /// if the step was created manually.
        /// </param>
        public ImplementationStep(Guid id, Guid projectId, int order, string title, string description, bool isAiGenerated, Guid? sourceArtifactId = null)
        {
            Id = id;
            ProjectId = projectId;
            Order = order;
            Title = title;
            Description = description;
            IsAiGenerated = isAiGenerated;
            SourceArtifactId = sourceArtifactId;
            Status = ImplementationStepStatus.Pending;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Gets the unique identifier of this step.
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Gets the identifier of the <see cref="Project"/> this step belongs to.
        /// </summary>
        public Guid ProjectId { get; private set; }

        /// <summary>
        /// Gets the 1-based position of this step within the implementation plan.
        /// </summary>
        public int Order { get; private set; }

        /// <summary>
        /// Gets the short title of the step.
        /// </summary>
        public string Title { get; private set; }

        /// <summary>
        /// Gets the detailed description of what must be implemented.
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// Gets a value indicating whether this step was AI-generated.
        /// Architects and developers can override or dismiss AI-generated steps.
        /// </summary>
        public bool IsAiGenerated { get; private set; }

        /// <summary>
        /// Gets the identifier of the <see cref="ProjectArtifact"/> that produced this step,
        /// or <see langword="null"/> if the step was created manually.
        /// </summary>
        public Guid? SourceArtifactId { get; private set; }

        /// <summary>
        /// Gets the current execution status of the step.
        /// </summary>
        public ImplementationStepStatus Status { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp when the step was created.
        /// </summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp of the last update to the step.
        /// </summary>
        public DateTime UpdatedAt { get; private set; }

        /// <summary>
        /// Transitions the step to <see cref="ImplementationStepStatus.InProgress"/>.
        /// </summary>
        public void Start()
        {
            Status = ImplementationStepStatus.InProgress;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Transitions the step to <see cref="ImplementationStepStatus.Done"/>.
        /// </summary>
        public void Complete()
        {
            Status = ImplementationStepStatus.Done;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Transitions the step to <see cref="ImplementationStepStatus.Skipped"/>.
        /// </summary>
        public void Skip()
        {
            Status = ImplementationStepStatus.Skipped;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Overrides the AI-generated content with manually authored details and clears the AI-generated flag.
        /// </summary>
        /// <param name="title">The new title.</param>
        /// <param name="description">The new description.</param>
        public void Override(string title, string description)
        {
            Title = title;
            Description = description;
            IsAiGenerated = false;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Changes the position of this step within the plan.
        /// </summary>
        /// <param name="order">The new 1-based order value.</param>
        public void Reorder(int order)
        {
            Order = order;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
