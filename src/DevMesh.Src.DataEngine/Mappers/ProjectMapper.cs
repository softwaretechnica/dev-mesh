using DevMesh.Src.DataEngine.Core.Domain;
using DevMesh.Src.DataEngine.Models.Projects;

namespace DevMesh.Src.DataEngine.Mappers
{
    /// <summary>
    /// Provides mapping between <see cref="Project"/> domain models and project view models.
    /// </summary>
    public static class ProjectMapper
    {
        /// <summary>
        /// Maps a <see cref="Project"/> domain model to a <see cref="ProjectResponse"/>.
        /// </summary>
        /// <param name="project">The domain model to map.</param>
        /// <returns>A <see cref="ProjectResponse"/> representing the project.</returns>
        public static ProjectResponse ToResponse(Project project)
        {
            return new ProjectResponse
            {
                Id = project.Id,
                OrganizationId = project.OrganizationId,
                Name = project.Name,
                Description = project.Description,
                Status = project.Status.ToString(),
                CreatedAt = project.CreatedAt,
                UpdatedAt = project.UpdatedAt,
                ArtifactCount = project.Artifacts.Count,
                MemberCount = project.Members.Count,
                ImplementationStepCount = project.ImplementationSteps.Count
            };
        }

        /// <summary>
        /// Maps a <see cref="Project"/> domain model to a lightweight <see cref="ProjectSummaryResponse"/>.
        /// </summary>
        /// <param name="project">The domain model to map.</param>
        /// <returns>A <see cref="ProjectSummaryResponse"/> representing the project.</returns>
        public static ProjectSummaryResponse ToSummaryResponse(Project project)
        {
            return new ProjectSummaryResponse
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                Status = project.Status.ToString(),
                CreatedAt = project.CreatedAt,
                ArtifactCount = project.Artifacts.Count,
                MemberCount = project.Members.Count
            };
        }
    }
}
