using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace DevMesh.Src.DataEngine.Core.DataStorage.Chroma
{
    public sealed class ChromaOptions
    {
        public string Uri { get; set; } = "http://localhost:8000";
        public string Tenant { get; set; } = "default_tenant";
        public string Database { get; set; } = "default_database";
        public string CollectionName { get; set; } = "devmesh_artifacts";
    }

    public sealed class DataEngineChromaClient
    {
        private readonly HttpClient _http;
        private readonly ChromaOptions _options;

        public DataEngineChromaClient(HttpClient httpClient, IOptions<ChromaOptions> options)
        {
            _http = httpClient;
            _options = options.Value;
            _http.BaseAddress = new Uri(_options.Uri);
        }

        private string CollectionsUrl =>
            $"/api/v2/tenants/{_options.Tenant}/databases/{_options.Database}/collections";

        public async Task<ChromaV2Collection> GetOrCreateCollectionAsync(CancellationToken cancellationToken = default)
        {
            var getResponse = await _http.GetAsync($"{CollectionsUrl}/{_options.CollectionName}", cancellationToken);

            if (getResponse.IsSuccessStatusCode)
            {
                var col = await getResponse.Content.ReadFromJsonAsync<ChromaCollectionDto>(cancellationToken: cancellationToken);
                return new ChromaV2Collection(_http, _options, col!.Id);
            }

            if (getResponse.StatusCode == HttpStatusCode.NotFound)
            {
                var createResponse = await _http.PostAsJsonAsync(CollectionsUrl, new { name = _options.CollectionName }, cancellationToken);
                createResponse.EnsureSuccessStatusCode();
                var col = await createResponse.Content.ReadFromJsonAsync<ChromaCollectionDto>(cancellationToken: cancellationToken);
                return new ChromaV2Collection(_http, _options, col!.Id);
            }

            getResponse.EnsureSuccessStatusCode();
            throw new InvalidOperationException("Unreachable");
        }

        public async Task DeleteAndRecreateCollectionAsync(CancellationToken cancellationToken = default)
        {
            var del = await _http.DeleteAsync($"{CollectionsUrl}/{_options.CollectionName}", cancellationToken);
            if (!del.IsSuccessStatusCode && del.StatusCode != HttpStatusCode.NotFound)
                del.EnsureSuccessStatusCode();

            var create = await _http.PostAsJsonAsync(CollectionsUrl, new { name = _options.CollectionName }, cancellationToken);
            create.EnsureSuccessStatusCode();
        }

        private sealed class ChromaCollectionDto
        {
            [JsonPropertyName("id")]
            public string Id { get; set; } = string.Empty;
        }
    }

    public sealed class ChromaV2Collection
    {
        private readonly HttpClient _http;
        private readonly string _itemsBase;

        internal ChromaV2Collection(HttpClient http, ChromaOptions options, string collectionId)
        {
            _http = http;
            _itemsBase = $"/api/v2/tenants/{options.Tenant}/databases/{options.Database}/collections/{collectionId}";
        }

        public async Task UpsertAsync(
            List<string> ids,
            List<float[]> embeddings,
            List<Dictionary<string, object>> metadatas,
            List<string> documents,
            CancellationToken cancellationToken = default)
        {
            var response = await _http.PostAsJsonAsync(
                $"{_itemsBase}/upsert",
                new { ids, embeddings, metadatas, documents },
                cancellationToken);
            response.EnsureSuccessStatusCode();
        }

        public async Task<List<ChromaEntry>> GetByArtifactIdAsync(string artifactId, CancellationToken cancellationToken = default)
        {
            var body = new
            {
                where = new Dictionary<string, object>
                {
                    ["artifactId"] = new Dictionary<string, string> { ["$eq"] = artifactId }
                },
                include = Array.Empty<string>()
            };
            var response = await _http.PostAsJsonAsync($"{_itemsBase}/get", body, cancellationToken);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<ChromaGetResponse>(cancellationToken: cancellationToken);
            return MapGetResponse(result!);
        }

        public async Task<List<ChromaEntry>> PeekAsync(int limit, CancellationToken cancellationToken = default)
        {
            var body = new { limit, include = new[] { "metadatas" } };
            var response = await _http.PostAsJsonAsync($"{_itemsBase}/get", body, cancellationToken);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<ChromaGetResponse>(cancellationToken: cancellationToken);
            return MapGetResponse(result!);
        }

        public async Task DeleteAsync(List<string> ids, CancellationToken cancellationToken = default)
        {
            var response = await _http.PostAsJsonAsync($"{_itemsBase}/delete", new { ids }, cancellationToken);
            response.EnsureSuccessStatusCode();
        }

        public async Task<List<ChromaQueryResult>> QueryAsync(
            float[] queryEmbedding,
            int nResults,
            CancellationToken cancellationToken = default)
        {
            var body = new
            {
                query_embeddings = new[] { queryEmbedding },
                n_results = nResults,
                include = new[] { "documents", "metadatas", "distances" }
            };
            var response = await _http.PostAsJsonAsync($"{_itemsBase}/query", body, cancellationToken);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<ChromaQueryResponse>(cancellationToken: cancellationToken);
            return MapQueryResponse(result!);
        }

        private static List<ChromaEntry> MapGetResponse(ChromaGetResponse r)
        {
            var list = new List<ChromaEntry>();
            for (int i = 0; i < r.Ids.Count; i++)
            {
                list.Add(new ChromaEntry(
                    r.Ids[i],
                    i < r.Documents.Count ? r.Documents[i] : string.Empty,
                    i < r.Metadatas.Count ? r.Metadatas[i] : new Dictionary<string, object>()));
            }
            return list;
        }

        private static List<ChromaQueryResult> MapQueryResponse(ChromaQueryResponse r)
        {
            var list = new List<ChromaQueryResult>();
            if (r.Ids.Count == 0) return list;
            var ids = r.Ids[0];
            var docs = r.Documents.Count > 0 ? r.Documents[0] : null;
            var metas = r.Metadatas.Count > 0 ? r.Metadatas[0] : null;
            var dists = r.Distances.Count > 0 ? r.Distances[0] : null;
            for (int i = 0; i < ids.Count; i++)
            {
                list.Add(new ChromaQueryResult(
                    ids[i],
                    docs != null && i < docs.Count ? docs[i] : string.Empty,
                    metas != null && i < metas.Count ? metas[i] : new Dictionary<string, object>(),
                    dists != null && i < dists.Count ? (float)dists[i] : 0f));
            }
            return list;
        }
    }

    // Response DTOs
    internal sealed class ChromaGetResponse
    {
        [JsonPropertyName("ids")] public List<string> Ids { get; set; } = new();
        [JsonPropertyName("documents")] public List<string> Documents { get; set; } = new();
        [JsonPropertyName("metadatas")] public List<Dictionary<string, object>> Metadatas { get; set; } = new();
    }

    internal sealed class ChromaQueryResponse
    {
        [JsonPropertyName("ids")] public List<List<string>> Ids { get; set; } = new();
        [JsonPropertyName("documents")] public List<List<string>> Documents { get; set; } = new();
        [JsonPropertyName("metadatas")] public List<List<Dictionary<string, object>>> Metadatas { get; set; } = new();
        [JsonPropertyName("distances")] public List<List<double>> Distances { get; set; } = new();
    }

    public sealed record ChromaEntry(string Id, string Document, Dictionary<string, object> Metadata);
    public sealed record ChromaQueryResult(string Id, string Document, Dictionary<string, object> Metadata, float Distance);
}
