using System;
using System.Collections.Generic;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Chroma
{
    /// <summary>
    /// Splits text into overlapping fixed-size word chunks suitable for embedding.
    /// </summary>
    public sealed class TextChunker : ITextChunker
    {
        private readonly int _chunkSize;
        private readonly int _overlap;

        /// <param name="chunkSize">Number of words per chunk.</param>
        /// <param name="overlap">Number of words shared between adjacent chunks.</param>
        public TextChunker(int chunkSize = 200, int overlap = 40)
        {
            if (chunkSize <= 0) 
                throw new ArgumentOutOfRangeException(nameof(chunkSize));

            if (overlap < 0 || overlap >= chunkSize) 
                throw new ArgumentOutOfRangeException(nameof(overlap));

            _chunkSize = chunkSize;
            _overlap = overlap;
        }

        public IReadOnlyList<TextChunk> Chunk(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return Array.Empty<TextChunk>();

            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var chunks = new List<TextChunk>();
            int step = _chunkSize - _overlap;
            int index = 0;

            for (int start = 0; start < words.Length; start += step)
            {
                int end = Math.Min(start + _chunkSize, words.Length);
                
                chunks.Add(new TextChunk(index++, string.Join(' ', words[start..end])));
                
                if (end == words.Length)    
                    break;
            }

            return chunks;
        }
    }
}
