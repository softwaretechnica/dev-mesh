using System.Threading;
using System.Threading.Tasks;

namespace DevMesh.Src.DataEngine.Core.Services
{
    public interface IReindexService
    {
        /// <summary>
        /// Checks whether the embedding model stored in Chroma differs from the currently configured model.
        /// Returns ModelMismatchInfo.Empty if the collection is empty (no mismatch possible).
        /// </summary>
        Task<ModelMismatchInfo> DetectModelMismatchAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Purges the Chroma collection and re-embeds every artifact from Postgres using the current model.
        /// </summary>
        Task<ReindexResult> ReindexAllAsync(CancellationToken cancellationToken = default);
    }

    public sealed class ModelMismatchInfo
    {
        public static readonly ModelMismatchInfo Empty = new ModelMismatchInfo(string.Empty, string.Empty);

        public string StoredModel { get; }
        public string CurrentModel { get; }
        public bool IsEmpty => string.IsNullOrEmpty(StoredModel);
        public bool IsMismatch => !IsEmpty && StoredModel != CurrentModel;

        public ModelMismatchInfo(string storedModel, string currentModel)
        {
            StoredModel = storedModel;
            CurrentModel = currentModel;
        }
    }

    public sealed record ReindexResult(int ArtifactsProcessed, int ChunksIndexed, bool Success, string ErrorMessage = "");
}
