using DevMesh.Src.DataEngine.Core.DataStorage.Chroma;
using DevMesh.Src.DataEngine.Core.DataStorage.Postgres;
using DevMesh.Src.DataEngine.Core.DataStorage.Postgres.Repositories;
using DevMesh.Src.DataEngine.Core.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Reflection;
using System.Threading.Tasks;

namespace DevMesh.Src.DataEngine;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly(), optional: true);

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        builder.Services.AddDbContext<DevMeshDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")));

        builder.Services.AddScoped<IOrganizationRepository, OrganizationRepository>();
        builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
        builder.Services.AddScoped<IArtifactRepository, ArtifactRepository>();
        builder.Services.AddScoped<IOrganizationService, OrganizationService>();
        builder.Services.AddScoped<IProjectService, ProjectService>();
        builder.Services.AddScoped<IArtifactService, ArtifactService>();

        // Chroma vector store
        builder.Services.Configure<ChromaOptions>(builder.Configuration.GetSection("Chroma"));
        builder.Services.AddHttpClient<DataEngineChromaClient>();
        builder.Services.AddSingleton<ITextChunker, TextChunker>();
        builder.Services.AddScoped<IVectorRepository, ChromaVectorRepository>();

        // Embedding service (OpenAI-compatible: works with Ollama & LM Studio)
        builder.Services.Configure<EmbeddingOptions>(builder.Configuration.GetSection("Embedding"));
        builder.Services.AddHttpClient<IEmbeddingService, OpenAiCompatibleEmbeddingService>();

        // Reindex service
        builder.Services.AddScoped<IReindexService, ReindexService>();

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<DevMeshDbContext>();
            db.Database.Migrate();

            // Warn if the embedding model has changed since the last index run
            var reindexService = scope.ServiceProvider.GetRequiredService<IReindexService>();
            var mismatch = await reindexService.DetectModelMismatchAsync();
            if (mismatch.IsMismatch)
            {
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
                logger.LogWarning(
                    "EMBEDDING MODEL MISMATCH: Chroma contains vectors from '{StoredModel}' but current model is '{CurrentModel}'. " +
                    "Search results will be incorrect until a full reindex is performed. POST /api/reindex to fix.",
                    mismatch.StoredModel, mismatch.CurrentModel);
            }
        }

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();
        app.MapControllers();

        app.Run();
    }
}

