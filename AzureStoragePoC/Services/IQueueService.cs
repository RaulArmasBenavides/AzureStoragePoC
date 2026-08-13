using AzureStoragePoC.Models;

namespace AzureStoragePoC.Services;

public interface IQueueService
{
    Task SendMessageAsync(string queueName, string message);
    Task<QueueReceiveResponseDto?> ReceiveMessageAsync(string queueName);
    Task DeleteMessageAsync(string queueName, string messageId, string popReceipt);
}
