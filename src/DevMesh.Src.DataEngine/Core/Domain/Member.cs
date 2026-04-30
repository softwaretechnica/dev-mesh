using System;

namespace DevMesh.Src.DataEngine.Core.Domain
{
    /// <summary>
    /// Represents a person who can be assigned to projects within the system.
    /// </summary>
    public class Member
    {
        /// <summary>
        /// Initializes a new instance of <see cref="Member"/>.
        /// </summary>
        /// <param name="id">The unique identifier of the member.</param>
        /// <param name="name">The full display name of the member.</param>
        /// <param name="email">The email address used to identify the member.</param>
        public Member(Guid id, string name, string email)
        {
            Id = id;
            Name = name;
            Email = email;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Gets the unique identifier of this member.
                /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Gets the full display name of the member.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Gets the email address of the member.
        /// </summary>
        public string Email { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp when the member was created.
        /// </summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp of the last update to the member.
        /// </summary>
        public DateTime UpdatedAt { get; private set; }

        /// <summary>
        /// Updates the display name and email of the member.
        /// </summary>
        /// <param name="name">The new display name.</param>
        /// <param name="email">The new email address.</param>
        public void UpdateDetails(string name, string email)
        {
            Name = name;
            Email = email;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
