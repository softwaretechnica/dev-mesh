using DevMesh.Src.DataEngine.Core.Domain;
using DevMesh.Src.DataEngine.Models.Organizations;

namespace DevMesh.Src.DataEngine.Mappers
{
    internal static class OrganizationMapper
    {
        internal static OrganizationResponse ToResponse(Organization domain)
        {
            return new OrganizationResponse
            {
                Id = domain.Id,
                Name = domain.Name,
                Description = domain.Description,
                CreatedAt = domain.CreatedAt,
                UpdatedAt = domain.UpdatedAt
            };
        }
    }
}
