using System;
using System.Threading;
using System.Threading.Tasks;
using DevMesh.Src.DataEngine.Core.DataStorage.Chroma;
using DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Repositories;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DevMesh.Src.DataEngine.Core.Services
{
    public sealed class ReindexService : IReindexService
    {
        private readonly IArtifactRepository _artifactRepository;
        private readonly IVectorRepository _vectorRepository;
        private readonly ITextChunker _chunker;
        private readonly string _currentModel;
        private readonly ILogger<ReindexService> _logger;

        public ReindexService(
            IArtifactRepository artifactRepository,
            IVectorRepository vectorRepository,
            ITextChunker chunker,
            IOptions<EmbeddingOptions> embeddingOptions,
            ILogger<ReindexService> logger)
        {
            _artifactRepository = artifactRepository;
            _vectorRepository = vectorRepository;
            _chunker = chunker;
            _currentModel = embeddingOptions.Value.Model;
            _logger = logger;
        }

        public async Task<ModelMismatchInfo> DetectModelMismatchAsync(CancellationToken cancellationToken = default)
        {
            var storedModel = await _vectorRepository.GetStoredEmbeddingModelAsync(cancellationToken);

            if (string.IsNullOrEmpty(storedModel))
                return ModelMismatchInfo.Empty;

            return new ModelMismatchInfo(storedModel, _currentModel);
        }

        public async Task<ReindexResult> ReindexAllAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogWarning("Starting full reindex. All existing vectors will be purged.");

            try
            {
                await _vectorRepository.PurgeCollectionAsync(cancellationToken);

                var artifacts = await _artifactRepository.GetAllAsync(cancellationToken);
                int totalChunks = 0;

                foreach (var artifact in artifacts)
                {
                    if (string.IsNullOrWhiteSpace(artifact.Content))
                        continue;

                    await _vectorRepository.UpsertArtifactAsync(artifact.Id, artifact.Content, cancellationToken);
                    totalChunks += _chunker.Chunk(artifact.Content).Count;
                    _logger.LogDebug("Reindexed artifact {ArtifactId}.", artifact.Id);
                }

                _logger.LogInformation("Reindex complete. {Artifacts} artifacts, {Chunks} chunks indexed with model '{Model}'.",
                    artifacts.Count, totalChunks, _currentModel);

                return new ReindexResult(artifacts.Count, totalChunks, Success: true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Reindex failed.");
                return new ReindexResult(0, 0, Success: false, ErrorMessage: ex.Message);
            }
        }
    }
}
