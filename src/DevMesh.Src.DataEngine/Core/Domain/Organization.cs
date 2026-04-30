using System;
using System.Collections.Generic;

namespace DevMesh.Src.DataEngine.Core.Domain
{
    /// <summary>
    /// Represents an organizational unit used to group projects and sub-organizations within a workspace.
    /// Large workspaces can be structured by nesting <see cref="Organization"/> instances hierarchically.
    /// </summary>
    public class Organization
    {
        private readonly List<Organization> _childOrganizations;
        private readonly List<Project> _projects;

        /// <summary>
        /// Initializes a new instance of <see cref="Organization"/>.
        /// </summary>
        /// <param name="id">The unique identifier of the organization.</param>
        /// <param name="name">The display name of the organization.</param>
        /// <param name="description">A short description of the organization's purpose.</param>
        public Organization(Guid id, string name, string description)
        {
            Id = id;
            Name = name;
            Description = description;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
            _childOrganizations = new List<Organization>();
            _projects = new List<Project>();
        }

        /// <summary>
        /// Gets the unique identifier of this organization.
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Gets the display name of the organization.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Gets the description of the organization.
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp when the organization was created.
        /// </summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp of the last update to the organization.
        /// </summary>
        public DateTime UpdatedAt { get; private set; }

        /// <summary>
        /// Gets the child organizations nested within this organization.
        /// </summary>
        public IReadOnlyList<Organization> ChildOrganizations => _childOrganizations.AsReadOnly();

        /// <summary>
        /// Gets the projects that belong to this organization.
        /// </summary>
        public IReadOnlyList<Project> Projects => _projects.AsReadOnly();

        /// <summary>
        /// Adds a child <see cref="Organization"/> nested under this one.
        /// </summary>
        /// <param name="organization">The child organization to add.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="organization"/> is null.</exception>
        public void AddChildOrganization(Organization organization)
        {
            if (organization == null) 
                throw new ArgumentNullException(nameof(organization));

            _childOrganizations.Add(organization);
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Adds a <see cref="Project"/> to this organization.
        /// </summary>
        /// <param name="project">The project to add.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="project"/> is null.</exception>
        public void AddProject(Project project)
        {
            if (project == null) 
                throw new ArgumentNullException(nameof(project));

            _projects.Add(project);
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Updates the display name and description of the organization.
        /// </summary>
        /// <param name="name">The new display name.</param>
        /// <param name="description">The new description.</param>
        public void UpdateDetails(string name, string description)
        {
            Name = name;
            Description = description;
            UpdatedAt = DateTime.UtcNow;
        }

        internal void SetTimestamps(DateTime createdAt, DateTime updatedAt)
        {
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }
    }
}
