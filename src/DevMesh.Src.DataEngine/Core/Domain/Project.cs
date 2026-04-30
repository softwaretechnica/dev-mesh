using System;
using System.Collections.Generic;

namespace DevMesh.Src.DataEngine.Core.Domain
{
    /// <summary>
    /// Represents a project that organizes artifacts such as requirements, architectural documents, code fragments, and tests.
    /// </summary>
    public class Project
    {
        private readonly List<ProjectArtifact> _artifacts;
        private readonly List<ProjectMember> _members;
        private readonly List<SyncSession> _syncSessions;
        private readonly List<ImplementationStep> _implementationSteps;
        private readonly List<BuildResult> _buildResults;
        private readonly List<TestRun> _testRuns;
        private readonly List<Tag> _tags;

        /// <summary>
        /// Initializes a new instance of <see cref="Project"/>.
        /// </summary>
        /// <param name="id">The unique identifier of the project.</param>
        /// <param name="organizationId">The identifier of the owning <see cref="Organization"/>.</param>
        /// <param name="name">The display name of the project.</param>
        /// <param name="description">A short description of the project's purpose.</param>
        public Project(Guid id, Guid organizationId, string name, string description)
        {
            Id = id;
            OrganizationId = organizationId;
            Name = name;
            Description = description;
            Status = ProjectStatus.Draft;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
            _artifacts = new List<ProjectArtifact>();
            _members = new List<ProjectMember>();
            _syncSessions = new List<SyncSession>();
            _implementationSteps = new List<ImplementationStep>();
            _buildResults = new List<BuildResult>();
            _testRuns = new List<TestRun>();
            _tags = new List<Tag>();
        }

        /// <summary>
        /// Gets the unique identifier of this project.
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Gets the identifier of the <see cref="Organization"/> that owns this project.
        /// </summary>
        public Guid OrganizationId { get; private set; }

        /// <summary>
        /// Gets the display name of the project.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Gets the description of the project.
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// Gets the current lifecycle status of the project.
        /// </summary>
        public ProjectStatus Status { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp when the project was created.
        /// </summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp of the last update to the project.
        /// </summary>
        public DateTime UpdatedAt { get; private set; }

        /// <summary>
        /// Gets the artifacts associated with this project.
        /// </summary>
        public IReadOnlyList<ProjectArtifact> Artifacts => _artifacts.AsReadOnly();

        /// <summary>
        /// Gets the members associated with this project and their roles.
        /// </summary>
        public IReadOnlyList<ProjectMember> Members => _members.AsReadOnly();

        /// <summary>
        /// Gets the sync sessions that have been run against this project.
        /// </summary>
        public IReadOnlyList<SyncSession> SyncSessions => _syncSessions.AsReadOnly();

        /// <summary>
        /// Gets the ordered implementation steps produced during the design phase.
        /// </summary>
        public IReadOnlyList<ImplementationStep> ImplementationSteps => _implementationSteps.AsReadOnly();

        /// <summary>
        /// Gets the build results associated with this project.
        /// </summary>
        public IReadOnlyList<BuildResult> BuildResults => _buildResults.AsReadOnly();

        /// <summary>
        /// Gets the test runs associated with this project.
        /// </summary>
        public IReadOnlyList<TestRun> TestRuns => _testRuns.AsReadOnly();

        /// <summary>
        /// Gets the tags applied to this project.
        /// </summary>
        public IReadOnlyList<Tag> Tags => _tags.AsReadOnly();

        /// <summary>
        /// Adds a <see cref="ProjectArtifact"/> to this project.
        /// </summary>
        /// <param name="artifact">The artifact to add.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="artifact"/> is null.</exception>
        public void AddArtifact(ProjectArtifact artifact)
        {
            if (artifact == null) 
                throw new ArgumentNullException(nameof(artifact));

            _artifacts.Add(artifact);
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Adds a <see cref="ProjectMember"/> to this project.
        /// </summary>
        /// <param name="member">The membership record to add.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="member"/> is null.</exception>
        public void AddMember(ProjectMember member)
        {
            if (member == null) 
                throw new ArgumentNullException(nameof(member));

            _members.Add(member);
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Adds a <see cref="SyncSession"/> record to this project.
        /// </summary>
        /// <param name="syncSession">The sync session to add.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="syncSession"/> is null.</exception>
        public void AddSyncSession(SyncSession syncSession)
        {
            if (syncSession == null) 
                throw new ArgumentNullException(nameof(syncSession));

            _syncSessions.Add(syncSession);
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Adds an <see cref="ImplementationStep"/> to the project's implementation plan.
        /// </summary>
        /// <param name="step">The implementation step to add.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="step"/> is null.</exception>
        public void AddImplementationStep(ImplementationStep step)
        {
            if (step == null) 
                throw new ArgumentNullException(nameof(step));

            _implementationSteps.Add(step);
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Adds a <see cref="BuildResult"/> to this project.
        /// </summary>
        /// <param name="buildResult">The build result to add.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="buildResult"/> is null.</exception>
        public void AddBuildResult(BuildResult buildResult)
        {
            if (buildResult == null) 
                throw new ArgumentNullException(nameof(buildResult));

            _buildResults.Add(buildResult);
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Adds a <see cref="TestRun"/> to this project.
        /// </summary>
        /// <param name="testRun">The test run to add.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="testRun"/> is null.</exception>
        public void AddTestRun(TestRun testRun)
        {
            if (testRun == null) 
                throw new ArgumentNullException(nameof(testRun));

            _testRuns.Add(testRun);
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Applies a <see cref="Tag"/> to this project.
        /// </summary>
        /// <param name="tag">The tag to apply.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="tag"/> is null.</exception>
        public void AddTag(Tag tag)
        {
            if (tag == null) 
                throw new ArgumentNullException(nameof(tag));

            _tags.Add(tag);
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Removes a <see cref="Tag"/> from this project by identifier.
        /// </summary>
        /// <param name="tagId">The identifier of the tag to remove.</param>
        public void RemoveTag(Guid tagId)
        {
            _tags.RemoveAll(t => t.Id == tagId);
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Transitions the project to <see cref="ProjectStatus.Active"/>.
        /// </summary>
        public void Activate()
        {
            Status = ProjectStatus.Active;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Transitions the project to <see cref="ProjectStatus.Archived"/>.
        /// </summary>
        public void Archive()
        {
            Status = ProjectStatus.Archived;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Updates the display name and description of the project.
        /// </summary>
        /// <param name="name">The new display name.</param>
        /// <param name="description">The new description.</param>
        public void UpdateDetails(string name, string description)
        {
            Name = name;
            Description = description;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Reconstitutes the project status when rehydrating from the database.
        /// </summary>
        internal void SetStatus(ProjectStatus status)
        {
            Status = status;
        }

        /// <summary>
        /// Reconstitutes the audit timestamps when rehydrating from the database.
        /// </summary>
        internal void SetTimestamps(DateTime createdAt, DateTime updatedAt)
        {
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }
    }
}
