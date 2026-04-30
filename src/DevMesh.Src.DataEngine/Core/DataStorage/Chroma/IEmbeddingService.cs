using System.Threading;
using System.Threading.Tasks;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Chroma
{
    public interface IEmbeddingService
    {
        /// <summary>
        /// Generates a vector embedding for the given text.
        /// </summary>
        Task<float[]> GetEmbeddingAsync(string text, CancellationToken cancellationToken = default);
    }
}
