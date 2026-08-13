using Azure.Storage.Blobs;
using AzureStoragePoC.Models;

namespace AzureStoragePoC.Services;

public class BlobService : IBlobService
{
    private readonly BlobContainerClient _containerClient;
    private readonly ILogger<BlobService> _logger;

    public BlobService(BlobContainerClient containerClient, ILogger<BlobService> logger)
    {
        _containerClient = containerClient;
        _logger = logger;
    }

    public async Task<BlobUploadResponseDto> UploadBlobAsync(string containerName, string blobName, string content)
    {
        try
        {
            var client = _containerClient.GetBlobClient(blobName);
            var bytes = System.Text.Encoding.UTF8.GetBytes(content);

            await client.UploadAsync(new BinaryData(bytes), overwrite: true);

            _logger.LogInformation("Blob {BlobName} uploaded to container {Container}", blobName, containerName);

            return new BlobUploadResponseDto
            {
                BlobName = blobName,
                Uri = client.Uri,
                UploadedAt = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading blob {BlobName}", blobName);
            throw;
        }
    }

    public async Task<string?> DownloadBlobAsync(string containerName, string blobName)
    {
        try
        {
            var client = _containerClient.GetBlobClient(blobName);

            if (!await client.ExistsAsync())
                return null;

            var download = await client.DownloadAsync();
            using var sr = new StreamReader(download.Value.Content);
            var content = await sr.ReadToEndAsync();

            _logger.LogInformation("Blob {BlobName} downloaded", blobName);
            return content;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error downloading blob {BlobName}", blobName);
            throw;
        }
    }

    public async Task<BlobListResponseDto> ListBlobsAsync(string containerName)
    {
        try
        {
            var blobs = new List<string>();

            await foreach (var blob in _containerClient.GetBlobsAsync())
            {
                blobs.Add(blob.Name);
            }

            _logger.LogInformation("Listed {Count} blobs in container {Container}", blobs.Count, containerName);

            return new BlobListResponseDto { BlobNames = blobs };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing blobs in container {Container}", containerName);
            throw;
        }
    }

    public async Task<bool> DeleteBlobAsync(string containerName, string blobName)
    {
        try
        {
            var client = _containerClient.GetBlobClient(blobName);
            var result = await client.DeleteIfExistsAsync();

            _logger.LogInformation("Blob {BlobName} deleted: {Success}", blobName, result.Value);
            return result.Value;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting blob {BlobName}", blobName);
            throw;
        }
    }
}
