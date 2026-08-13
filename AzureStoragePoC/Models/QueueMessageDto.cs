namespace AzureStoragePoC.Models;

public class QueueMessageDto
{
    public string Message { get; set; } = string.Empty;
}

public class QueueReceiveResponseDto
{
    public string MessageId { get; set; } = string.Empty;
    public string MessageText { get; set; } = string.Empty;
    public string PopReceipt { get; set; } = string.Empty;
}
