using System;

namespace DevMesh.Src.DataEngine.Core.Domain
{
    /// <summary>
    /// A lightweight label that can be applied to a <see cref="Project"/> or <see cref="ProjectArtifact"/>
    /// to enable filtering and scoped RAG retrieval.
    /// </summary>
    public class Tag
    {
        /// <summary>
        /// Initializes a new instance of <see cref="Tag"/>.
        /// </summary>
        /// <param name="id">The unique identifier of the tag.</param>
        /// <param name="name">The label text (e.g. "auth", "v2", "spike").</param>
        public Tag(Guid id, string name)
        {
            Id = id;
            Name = name;
        }

        /// <summary>
        /// Gets the unique identifier of this tag.
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Gets the label text of this tag.
        /// </summary>
        public string Name { get; private set; }
    }
}
