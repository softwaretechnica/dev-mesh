using System;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Entities
{
    /// <summary>
    /// EF Core entity representing a tag label.
    /// Tags are joined to projects and artifacts via join tables.
    /// </summary>
    public class TagEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}
