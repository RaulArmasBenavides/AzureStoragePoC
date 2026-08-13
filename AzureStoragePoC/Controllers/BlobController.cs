using Microsoft.AspNetCore.Mvc;
using AzureStoragePoC.Models;
using AzureStoragePoC.Services;

namespace AzureStoragePoC.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlobController : ControllerBase
{
    private readonly IBlobService _blobService;
    private readonly ILogger<BlobController> _logger;

    public BlobController(IBlobService blobService, ILogger<BlobController> logger)
    {
        _blobService = blobService;
        _logger = logger;
    }

    [HttpPost("upload")]
    public async Task<ActionResult<BlobUploadResponseDto>> UploadBlob(
        [FromQuery] string containerName,
        [FromBody] BlobFileDto file)
    {
        try
        {
            var result = await _blobService.UploadBlobAsync(containerName, file.Name, file.Content);
            return CreatedAtAction(nameof(DownloadBlob), new { containerName, blobName = file.Name }, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading blob");
            return StatusCode(500, new { message = "Error uploading blob", error = ex.Message });
        }
    }

    [HttpGet("download")]
    public async Task<ActionResult<string>> DownloadBlob(
        [FromQuery] string containerName,
        [FromQuery] string blobName)
    {
        try
        {
            var content = await _blobService.DownloadBlobAsync(containerName, blobName);

            if (content == null)
                return NotFound(new { message = "Blob not found" });

            return Ok(new { blobName, content });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error downloading blob");
            return StatusCode(500, new { message = "Error downloading blob", error = ex.Message });
        }
    }

    [HttpGet("list")]
    public async Task<ActionResult<BlobListResponseDto>> ListBlobs([FromQuery] string containerName)
    {
        try
        {
            var result = await _blobService.ListBlobsAsync(containerName);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing blobs");
            return StatusCode(500, new { message = "Error listing blobs", error = ex.Message });
        }
    }

    [HttpDelete("delete")]
    public async Task<ActionResult> DeleteBlob(
        [FromQuery] string containerName,
        [FromQuery] string blobName)
    {
        try
        {
            var result = await _blobService.DeleteBlobAsync(containerName, blobName);

            if (!result)
                return NotFound(new { message = "Blob not found" });

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting blob");
            return StatusCode(500, new { message = "Error deleting blob", error = ex.Message });
        }
    }
}
