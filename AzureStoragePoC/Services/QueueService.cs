using Azure.Storage.Queues;
using AzureStoragePoC.Models;

namespace AzureStoragePoC.Services;

public class QueueService : IQueueService
{
    private readonly QueueClient _queueClient;
    private readonly ILogger<QueueService> _logger;

    public QueueService(QueueClient queueClient, ILogger<QueueService> logger)
    {
        _queueClient = queueClient;
        _logger = logger;
    }

    public async Task SendMessageAsync(string queueName, string message)
    {
        try
        {
            await _queueClient.SendMessageAsync(message);
            _logger.LogInformation("Message sent to queue {Queue}", queueName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message to queue {Queue}", queueName);
            throw;
        }
    }

    public async Task<QueueReceiveResponseDto?> ReceiveMessageAsync(string queueName)
    {
        try
        {
            var message = await _queueClient.ReceiveMessageAsync();

            if (message.Value == null)
                return null;

            return new QueueReceiveResponseDto
            {
                MessageId = message.Value.MessageId,
                MessageText = message.Value.MessageText,
                PopReceipt = message.Value.PopReceipt
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error receiving message from queue {Queue}", queueName);
            throw;
        }
    }

    public async Task DeleteMessageAsync(string queueName, string messageId, string popReceipt)
    {
        try
        {
            await _queueClient.DeleteMessageAsync(messageId, popReceipt);
            _logger.LogInformation("Message {MessageId} deleted from queue {Queue}", messageId, queueName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting message from queue {Queue}", queueName);
            throw;
        }
    }
}
