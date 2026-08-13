using Microsoft.AspNetCore.Mvc;
using AzureStoragePoC.Models;
using AzureStoragePoC.Services;

namespace AzureStoragePoC.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QueueController : ControllerBase
{
    private readonly IQueueService _queueService;
    private readonly ILogger<QueueController> _logger;

    public QueueController(IQueueService queueService, ILogger<QueueController> logger)
    {
        _queueService = queueService;
        _logger = logger;
    }

    [HttpPost("send")]
    public async Task<ActionResult> SendMessage(
        [FromQuery] string queueName,
        [FromBody] QueueMessageDto dto)
    {
        try
        {
            await _queueService.SendMessageAsync(queueName, dto.Message);
            return Ok(new { message = "Message sent successfully", queueName });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message to queue");
            return StatusCode(500, new { message = "Error sending message", error = ex.Message });
        }
    }

    [HttpGet("receive")]
    public async Task<ActionResult> ReceiveMessage([FromQuery] string queueName)
    {
        try
        {
            var message = await _queueService.ReceiveMessageAsync(queueName);

            if (message == null)
                return NotFound(new { message = "No messages in queue" });

            return Ok(message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error receiving message from queue");
            return StatusCode(500, new { message = "Error receiving message", error = ex.Message });
        }
    }

    [HttpDelete("delete")]
    public async Task<ActionResult> DeleteMessage(
        [FromQuery] string queueName,
        [FromQuery] string messageId,
        [FromQuery] string popReceipt)
    {
        try
        {
            await _queueService.DeleteMessageAsync(queueName, messageId, popReceipt);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting message from queue");
            return StatusCode(500, new { message = "Error deleting message", error = ex.Message });
        }
    }
}
