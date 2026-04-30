using System.Linq;
using DevMesh.Src.DataEngine.Core.Domain;
using DevMesh.Src.DataEngine.Models.Artifacts;

namespace DevMesh.Src.DataEngine.Mappers
{
    /// <summary>
    /// Provides mapping between <see cref="ProjectArtifact"/> domain models and artifact view models.
    /// </summary>
    public static class ArtifactMapper
    {
        /// <summary>
        /// Maps a <see cref="ProjectArtifact"/> domain model to an <see cref="ArtifactResponse"/>.
        /// </summary>
        /// <param name="artifact">The domain model to map.</param>
        /// <returns>An <see cref="ArtifactResponse"/> representing the artifact.</returns>
        public static ArtifactResponse ToResponse(ProjectArtifact artifact)
        {
            return new ArtifactResponse
            {
                Id = artifact.Id,
                ProjectId = artifact.ProjectId,
                Name = artifact.Name,
                Description = artifact.Description,
                Type = artifact.Type.ToString(),
                Content = artifact.Content,
                IsSyncedToVector = artifact.IsSyncedToVector,
                CreatedAt = artifact.CreatedAt,
                UpdatedAt = artifact.UpdatedAt,
                VersionCount = artifact.Versions.Count,
                Tags = artifact.Tags.Select(t => t.Name).ToList()
            };
        }

        /// <summary>
        /// Maps a <see cref="ProjectArtifact"/> domain model to a lightweight <see cref="ArtifactSummaryResponse"/>.
        /// </summary>
        /// <param name="artifact">The domain model to map.</param>
        /// <returns>An <see cref="ArtifactSummaryResponse"/> representing the artifact.</returns>
        public static ArtifactSummaryResponse ToSummaryResponse(ProjectArtifact artifact)
        {
            return new ArtifactSummaryResponse
            {
                Id = artifact.Id,
                Name = artifact.Name,
                Description = artifact.Description,
                Type = artifact.Type.ToString(),
                IsSyncedToVector = artifact.IsSyncedToVector,
                UpdatedAt = artifact.UpdatedAt
            };
        }

        /// <summary>
        /// Maps an <see cref="ArtifactVersion"/> domain model to an <see cref="ArtifactVersionResponse"/>.
        /// </summary>
        /// <param name="version">The domain model to map.</param>
        /// <returns>An <see cref="ArtifactVersionResponse"/> representing the version.</returns>
        public static ArtifactVersionResponse ToVersionResponse(ArtifactVersion version)
        {
            return new ArtifactVersionResponse
            {
                Id = version.Id,
                VersionNumber = version.VersionNumber,
                Content = version.Content,
                CreatedByMemberId = version.CreatedByMemberId,
                CreatedAt = version.CreatedAt
            };
        }
    }
}
