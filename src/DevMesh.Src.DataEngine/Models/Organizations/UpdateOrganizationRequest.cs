using System.ComponentModel.DataAnnotations;

namespace DevMesh.Src.DataEngine.Models.Organizations
{
    public class UpdateOrganizationRequest
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [MaxLength(2000)]
        public string Description { get; set; }
    }
}
