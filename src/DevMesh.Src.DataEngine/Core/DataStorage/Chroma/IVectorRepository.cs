using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Chroma
{
    public interface IVectorRepository
    {
        /// <summary>
        /// Chunks the artifact content, generates embeddings, and upserts all chunks into Chroma.
        /// </summary>
        Task UpsertArtifactAsync(Guid artifactId, string content, CancellationToken cancellationToken = default);

        /// <summary>
        /// Removes all vector chunks belonging to the artifact.
        /// </summary>
        Task DeleteArtifactAsync(Guid artifactId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Searches for the top-k most similar chunks to the query text.
        /// </summary>
        Task<IReadOnlyList<VectorSearchResult>> SearchAsync(string query, int topK = 5, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the embedding model name stored on an existing chunk, or null if the collection is empty.
        /// Used to detect model mismatches before searching or reindexing.
        /// </summary>
        Task<string> GetStoredEmbeddingModelAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Drops and recreates the Chroma collection, wiping all vectors.
        /// </summary>
        Task PurgeCollectionAsync(CancellationToken cancellationToken = default);
    }

    public sealed record VectorSearchResult(string ChunkId, Guid ArtifactId, int ChunkIndex, string Content, float Distance);
}
