using System;
using System.Collections.Generic;

namespace DevMesh.Src.DataEngine.Core.Domain
{
    /// <summary>
    /// Represents a document or artifact associated with a <see cref="Project"/>, such as a requirement,
    /// architectural document, code fragment, solution, or test.
    /// </summary>
    /// <remarks>
    /// Artifacts are stored in human-readable form and can be synced to the vector database
    /// for RAG retrieval. <see cref="IsSyncedToVector"/> tracks whether the current content
    /// has been pushed to the vector store. Every call to <see cref="UpdateContent"/> snapshots
    /// the previous content as an <see cref="ArtifactVersion"/> before applying the change.
    /// </remarks>
    public class ProjectArtifact
    {
        private readonly List<ArtifactVersion> _versions;
        private readonly List<Tag> _tags;

        /// <summary>
        /// Initializes a new instance of <see cref="ProjectArtifact"/>.
        /// </summary>
        /// <param name="id">The unique identifier of the artifact.</param>
        /// <param name="projectId">The identifier of the owning <see cref="Project"/>.</param>
        /// <param name="name">The display name of the artifact.</param>
        /// <param name="description">A short description of the artifact's purpose.</param>
        /// <param name="type">The <see cref="ArtifactType"/> classifying this artifact.</param>
        /// <param name="content">The human-readable content of the artifact.</param>
        public ProjectArtifact(Guid id, Guid projectId, string name, string description, ArtifactType type, string content)
        {
            Id = id;
            ProjectId = projectId;
            Name = name;
            Description = description;
            Type = type;
            Content = content;
            IsSyncedToVector = false;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
            _versions = new List<ArtifactVersion>();
            _tags = new List<Tag>();
        }

        /// <summary>
        /// Gets the unique identifier of this artifact.
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Gets the identifier of the <see cref="Project"/> that owns this artifact.
        /// </summary>
        public Guid ProjectId { get; private set; }

        /// <summary>
        /// Gets the display name of the artifact.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Gets the description of the artifact.
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// Gets the <see cref="ArtifactType"/> that classifies this artifact.
        /// </summary>
        public ArtifactType Type { get; private set; }

        /// <summary>
        /// Gets the human-readable content of the artifact.
        /// </summary>
        public string Content { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the current content has been synced to the vector database.
        /// This is set to <see langword="false"/> whenever <see cref="Content"/> is updated.
        /// </summary>
        public bool IsSyncedToVector { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp when the artifact was created.
        /// </summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp of the last update to the artifact.
        /// </summary>
        public DateTime UpdatedAt { get; private set; }

        /// <summary>
        /// Gets the version history of this artifact's content, ordered oldest-first.
        /// </summary>
        public IReadOnlyList<ArtifactVersion> Versions => _versions.AsReadOnly();

        /// <summary>
        /// Gets the tags applied to this artifact.
        /// </summary>
        public IReadOnlyList<Tag> Tags => _tags.AsReadOnly();

        /// <summary>
        /// Updates the content of the artifact. The previous content is snapshotted as an
        /// <see cref="ArtifactVersion"/> before the change is applied, and the artifact is
        /// marked as out-of-sync with the vector database.
        /// </summary>
        /// <param name="content">The new content to set.</param>
        /// <param name="versionId">The identifier to assign to the new <see cref="ArtifactVersion"/> snapshot.</param>
        /// <param name="updatedByMemberId">The identifier of the <see cref="Member"/> making the change.</param>
        public void UpdateContent(string content, Guid versionId, Guid updatedByMemberId)
        {
            var snapshot = new ArtifactVersion(versionId, Id, _versions.Count + 1, Content, updatedByMemberId);
            _versions.Add(snapshot);

            Content = content;
            IsSyncedToVector = false;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Updates the display name and description of the artifact.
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
        /// Marks this artifact as synced to the vector database.
        /// Called after a successful sync operation.
        /// </summary>
        public void MarkSyncedToVector()
        {
            IsSyncedToVector = true;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Applies a <see cref="Tag"/> to this artifact.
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
        /// Removes a <see cref="Tag"/> from this artifact by identifier.
        /// </summary>
        /// <param name="tagId">The identifier of the tag to remove.</param>
        public void RemoveTag(Guid tagId)
        {
            _tags.RemoveAll(t => t.Id == tagId);
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Reconstitutes the synced-to-vector flag when rehydrating from the database.
        /// </summary>
        internal void SetSyncedToVector(bool value)
        {
            IsSyncedToVector = value;
        }

        /// <summary>
        /// Reconstitutes the audit timestamps when rehydrating from the database.
        /// </summary>
        internal void SetTimestamps(DateTime createdAt, DateTime updatedAt)
        {
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Appends a version snapshot when rehydrating from the database.
        /// </summary>
        internal void AddVersion(ArtifactVersion version)
        {
            _versions.Add(version);
        }
    }
}
