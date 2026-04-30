using System.Collections.Generic;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Chroma
{
    public interface ITextChunker
    {
        IReadOnlyList<TextChunk> Chunk(string text);
    }

    public sealed record TextChunk(int Index, string Content);
}
