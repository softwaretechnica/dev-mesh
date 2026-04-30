using System;

namespace DevMesh.Src.DataEngine.Models.Organizations
{
    public class OrganizationResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
