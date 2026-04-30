using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Chroma
{
    public sealed class EmbeddingOptions
    {
        public string BaseUrl { get; set; } = "http://localhost:11434";
        public string Model { get; set; } = "nomic-embed-text";
    }

    /// <summary>
    /// Calls an OpenAI-compatible /v1/embeddings endpoint.
    /// Works with Ollama, LM Studio, and the real OpenAI API.
    /// </summary>
    public sealed class OpenAiCompatibleEmbeddingService : IEmbeddingService
    {
        private readonly HttpClient _http;
        private readonly EmbeddingOptions _options;

        public OpenAiCompatibleEmbeddingService(HttpClient http, IOptions<EmbeddingOptions> options)
        {
            _http = http;
            _options = options.Value;
            _http.BaseAddress = new Uri(_options.BaseUrl.TrimEnd('/') + "/");
        }

        public async Task<float[]> GetEmbeddingAsync(string text, CancellationToken cancellationToken = default)
        {
            var request = new EmbeddingRequest { Model = _options.Model, Input = text };
            var response = await _http.PostAsJsonAsync("v1/embeddings", request, cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<EmbeddingResponse>(cancellationToken: cancellationToken);
            return result?.Data?.FirstOrDefault()?.Embedding
                ?? throw new InvalidOperationException("Embedding response contained no data.");
        }

        private sealed class EmbeddingRequest
        {
            [JsonPropertyName("model")]
            public string Model { get; set; }

            [JsonPropertyName("input")]
            public string Input { get; set; }
        }

        private sealed class EmbeddingResponse
        {
            [JsonPropertyName("data")]
            public EmbeddingData[] Data { get; set; }
        }

        private sealed class EmbeddingData
        {
            [JsonPropertyName("embedding")]
            public float[] Embedding { get; set; }
        }
    }
}
