using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Chroma
{
    public sealed class ChromaVectorRepository : IVectorRepository
    {
        private readonly DataEngineChromaClient _chromaClient;
        private readonly IEmbeddingService _embedding;
        private readonly ITextChunker _chunker;
        private readonly ILogger<ChromaVectorRepository> _logger;
        private readonly string _embeddingModel;

        public ChromaVectorRepository(
            DataEngineChromaClient chromaClient,
            IEmbeddingService embedding,
            ITextChunker chunker,
            IOptions<EmbeddingOptions> embeddingOptions,
            ILogger<ChromaVectorRepository> logger)
        {
            _chromaClient = chromaClient;
            _embedding = embedding;
            _chunker = chunker;
            _logger = logger;
            _embeddingModel = embeddingOptions.Value.Model;
        }

        public async Task UpsertArtifactAsync(Guid artifactId, string content, CancellationToken cancellationToken = default)
        {
            var collection = await _chromaClient.GetOrCreateCollectionAsync(cancellationToken);
            var chunks = _chunker.Chunk(content);

            if (chunks.Count == 0)
                return;

            var ids = new List<string>(chunks.Count);
            var embeddings = new List<float[]>(chunks.Count);
            var metadatas = new List<Dictionary<string, object>>(chunks.Count);
            var documents = new List<string>(chunks.Count);

            foreach (var chunk in chunks)
            {
                var vector = await _embedding.GetEmbeddingAsync(chunk.Content, cancellationToken);

                ids.Add(BuildChunkId(artifactId, chunk.Index));
                embeddings.Add(vector);
                documents.Add(chunk.Content);
                metadatas.Add(new Dictionary<string, object>
                {
                    ["artifactId"] = artifactId.ToString(),
                    ["chunkIndex"] = chunk.Index,
                    ["embeddingModel"] = _embeddingModel
                });
            }

            await collection.UpsertAsync(ids, embeddings, metadatas, documents, cancellationToken);
            _logger.LogInformation("Upserted {Count} chunks for artifact {ArtifactId}.", chunks.Count, artifactId);
        }

        public async Task DeleteArtifactAsync(Guid artifactId, CancellationToken cancellationToken = default)
        {
            var collection = await _chromaClient.GetOrCreateCollectionAsync(cancellationToken);
            var entries = await collection.GetByArtifactIdAsync(artifactId.ToString(), cancellationToken);

            if (entries.Count == 0)
                return;

            var ids = entries.Select(e => e.Id).ToList();
            await collection.DeleteAsync(ids, cancellationToken);
            _logger.LogInformation("Deleted {Count} chunks for artifact {ArtifactId}.", ids.Count, artifactId);
        }

        public async Task<IReadOnlyList<VectorSearchResult>> SearchAsync(string query, int topK = 5, CancellationToken cancellationToken = default)
        {
            var collection = await _chromaClient.GetOrCreateCollectionAsync(cancellationToken);
            var queryVector = await _embedding.GetEmbeddingAsync(query, cancellationToken);
            var results = await collection.QueryAsync(queryVector, topK, cancellationToken);

            return results.Select(r => new VectorSearchResult(
                ChunkId: r.Id,
                ArtifactId: Guid.Parse(GetMetaString(r.Metadata, "artifactId")),
                ChunkIndex: GetMetaInt(r.Metadata, "chunkIndex"),
                Content: r.Document,
                Distance: r.Distance
            )).ToList();
        }

        public async Task<string> GetStoredEmbeddingModelAsync(CancellationToken cancellationToken = default)
        {
            var collection = await _chromaClient.GetOrCreateCollectionAsync(cancellationToken);
            var entries = await collection.PeekAsync(1, cancellationToken);

            if (entries.Count == 0)
                return string.Empty;

            return GetMetaString(entries[0].Metadata, "embeddingModel");
        }

        public async Task PurgeCollectionAsync(CancellationToken cancellationToken = default)
        {
            await _chromaClient.DeleteAndRecreateCollectionAsync(cancellationToken);
            _logger.LogWarning("Chroma collection purged. All vectors have been deleted.");
        }

        private static string BuildChunkId(Guid artifactId, int chunkIndex)
            => $"{artifactId}__chunk_{chunkIndex}";

        private static string GetMetaString(Dictionary<string, object> meta, string key)
        {
            if (!meta.TryGetValue(key, out var val)) return string.Empty;
            return val is JsonElement je ? je.GetString() ?? string.Empty : val?.ToString() ?? string.Empty;
        }

        private static int GetMetaInt(Dictionary<string, object> meta, string key)
        {
            if (!meta.TryGetValue(key, out var val)) return 0;
            return val is JsonElement je ? je.GetInt32() : Convert.ToInt32(val);
        }
    }
}
