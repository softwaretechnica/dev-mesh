using System;
using System.Linq;
using DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Entities;
using DevMesh.Src.DataEngine.Core.Domain;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Postgres
{
    /// <summary>
    /// Maps between EF Core entities and domain models.
    /// </summary>
    internal static class PostgresMapper
    {
        // -------------------------------------------------------------------------
        // Organization
        // -------------------------------------------------------------------------

        internal static Organization ToDomain(OrganizationEntity entity)
        {
            var org = new Organization(entity.Id, entity.Name, entity.Description ?? string.Empty);
            org.SetTimestamps(entity.CreatedAt, entity.UpdatedAt);
            return org;
        }

        internal static OrganizationEntity ToEntity(Organization domain)
        {
            return new OrganizationEntity
            {
                Id = domain.Id,
                Name = domain.Name,
                Description = domain.Description,
                CreatedAt = domain.CreatedAt,
                UpdatedAt = domain.UpdatedAt
            };
        }

        internal static void UpdateEntity(OrganizationEntity entity, Organization domain)
        {
            entity.Name = domain.Name;
            entity.Description = domain.Description;
            entity.UpdatedAt = domain.UpdatedAt;
        }

        // -------------------------------------------------------------------------
        // Project
        // -------------------------------------------------------------------------

        internal static Project ToDomain(ProjectEntity entity)
        {
            var project = new Project(entity.Id, entity.OrganizationId, entity.Name, entity.Description);
            project.SetStatus(Enum.Parse<ProjectStatus>(entity.Status, ignoreCase: true));
            project.SetTimestamps(entity.CreatedAt, entity.UpdatedAt);

            foreach (var artifactEntity in entity.Artifacts ?? Enumerable.Empty<ProjectArtifactEntity>())
                project.AddArtifact(ToDomain(artifactEntity));

            foreach (var memberEntity in entity.Members ?? Enumerable.Empty<ProjectMemberEntity>())
                project.AddMember(ToDomain(memberEntity));

            return project;
        }

        internal static ProjectEntity ToEntity(Project domain)
        {
            return new ProjectEntity
            {
                Id = domain.Id,
                OrganizationId = domain.OrganizationId,
                Name = domain.Name,
                Description = domain.Description,
                Status = domain.Status.ToString(),
                CreatedAt = domain.CreatedAt,
                UpdatedAt = domain.UpdatedAt
            };
        }

        internal static void UpdateEntity(ProjectEntity entity, Project domain)
        {
            entity.Name = domain.Name;
            entity.Description = domain.Description;
            entity.Status = domain.Status.ToString();
            entity.UpdatedAt = domain.UpdatedAt;
        }

        // -------------------------------------------------------------------------
        // ProjectArtifact
        // -------------------------------------------------------------------------

        internal static ProjectArtifact ToDomain(ProjectArtifactEntity entity)
        {
            var artifact = new ProjectArtifact(
                entity.Id,
                entity.ProjectId,
                entity.Name,
                entity.Description,
                Enum.Parse<ArtifactType>(entity.Type, ignoreCase: true),
                entity.Content);

            artifact.SetSyncedToVector(entity.IsSyncedToVector);
            artifact.SetTimestamps(entity.CreatedAt, entity.UpdatedAt);

            foreach (var versionEntity in entity.Versions ?? Enumerable.Empty<ArtifactVersionEntity>())
                artifact.AddVersion(ToDomain(versionEntity));

            return artifact;
        }

        internal static ProjectArtifactEntity ToEntity(ProjectArtifact domain)
        {
            return new ProjectArtifactEntity
            {
                Id = domain.Id,
                ProjectId = domain.ProjectId,
                Name = domain.Name,
                Description = domain.Description,
                Type = domain.Type.ToString(),
                Content = domain.Content,
                IsSyncedToVector = domain.IsSyncedToVector,
                CreatedAt = domain.CreatedAt,
                UpdatedAt = domain.UpdatedAt
            };
        }

        internal static void UpdateEntity(ProjectArtifactEntity entity, ProjectArtifact domain)
        {
            entity.Name = domain.Name;
            entity.Description = domain.Description;
            entity.Content = domain.Content;
            entity.IsSyncedToVector = domain.IsSyncedToVector;
            entity.UpdatedAt = domain.UpdatedAt;
        }

        // -------------------------------------------------------------------------
        // ArtifactVersion
        // -------------------------------------------------------------------------

        internal static ArtifactVersion ToDomain(ArtifactVersionEntity entity)
        {
            return new ArtifactVersion(entity.Id, entity.ArtifactId, entity.VersionNumber, entity.Content, entity.CreatedByMemberId);
        }

        internal static ArtifactVersionEntity ToEntity(ArtifactVersion domain)
        {
            return new ArtifactVersionEntity
            {
                Id = domain.Id,
                ArtifactId = domain.ArtifactId,
                VersionNumber = domain.VersionNumber,
                Content = domain.Content,
                CreatedByMemberId = domain.CreatedByMemberId,
                CreatedAt = domain.CreatedAt
            };
        }

        // -------------------------------------------------------------------------
        // ProjectMember
        // -------------------------------------------------------------------------

        internal static ProjectMember ToDomain(ProjectMemberEntity entity)
        {
            return new ProjectMember(entity.Id, entity.ProjectId, entity.MemberId, Enum.Parse<Role>(entity.Role, ignoreCase: true));
        }
    }
}
