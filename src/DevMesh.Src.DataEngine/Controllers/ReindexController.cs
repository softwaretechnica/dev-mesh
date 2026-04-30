using System.Threading;
using System.Threading.Tasks;
using DevMesh.Src.DataEngine.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace DevMesh.Src.DataEngine.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReindexController : ControllerBase
{
    private readonly IReindexService _reindexService;

    public ReindexController(IReindexService reindexService)
    {
        _reindexService = reindexService;
    }

    /// <summary>
    /// Checks whether the embedding model stored in Chroma matches the currently configured model.
    /// </summary>
    [HttpGet("status")]
    public async Task<IActionResult> GetStatus(CancellationToken cancellationToken)
    {
        var mismatch = await _reindexService.DetectModelMismatchAsync(cancellationToken);

        if (mismatch.IsEmpty)
            return Ok(new { status = "empty", message = "No vectors indexed yet." });

        if (mismatch.IsMismatch)
            return Ok(new
            {
                status = "mismatch",
                storedModel = mismatch.StoredModel,
                currentModel = mismatch.CurrentModel,
                message = "Embedding model has changed. A full reindex is required."
            });

        return Ok(new
        {
            status = "ok",
            model = mismatch.CurrentModel,
            message = "Stored and current embedding models match."
        });
    }

    /// <summary>
    /// Purges the Chroma collection and re-embeds all artifacts using the current embedding model.
    /// This operation can take a long time depending on the number of artifacts.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> TriggerReindex(CancellationToken cancellationToken)
    {
        var result = await _reindexService.ReindexAllAsync(cancellationToken);

        if (!result.Success)
            return StatusCode(500, new { error = result.ErrorMessage });

        return Ok(new
        {
            artifactsProcessed = result.ArtifactsProcessed,
            chunksIndexed = result.ChunksIndexed,
            message = "Reindex completed successfully."
        });
    }
}
