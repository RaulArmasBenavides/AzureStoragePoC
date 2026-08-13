using AzureStoragePoC.Models;

namespace AzureStoragePoC.Services;

public interface IBlobService
{
    Task<BlobUploadResponseDto> UploadBlobAsync(string containerName, string blobName, string content);
    Task<string?> DownloadBlobAsync(string containerName, string blobName);
    Task<BlobListResponseDto> ListBlobsAsync(string containerName);
    Task<bool> DeleteBlobAsync(string containerName, string blobName);
}
