namespace AzureStoragePoC.Models;

public class BlobFileDto
{
    public string Name { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}

public class BlobListResponseDto
{
    public List<string> BlobNames { get; set; } = new();
}

public class BlobUploadResponseDto
{
    public string BlobName { get; set; } = string.Empty;
    public Uri Uri { get; set; } = null!;
    public DateTime UploadedAt { get; set; }
}
