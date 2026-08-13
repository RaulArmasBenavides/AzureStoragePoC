using Microsoft.AspNetCore.Mvc;
using AzureStoragePoC.Models;
using AzureStoragePoC.Services;

namespace AzureStoragePoC.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TableController : ControllerBase
{
    private readonly ITableService _tableService;
    private readonly ILogger<TableController> _logger;

    public TableController(ITableService tableService, ILogger<TableController> logger)
    {
        _tableService = tableService;
        _logger = logger;
    }

    [HttpPost("create")]
    public async Task<ActionResult> CreateEntity(
        [FromQuery] string tableName,
        [FromBody] TableEntityDto entity)
    {
        try
        {
            await _tableService.CreateEntityAsync(tableName, entity);
            return CreatedAtAction(nameof(GetEntity), new { tableName, partitionKey = entity.PartitionKey, rowKey = entity.RowKey }, entity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating entity");
            return StatusCode(500, new { message = "Error creating entity", error = ex.Message });
        }
    }

    [HttpGet("get")]
    public async Task<ActionResult<TableEntityDto>> GetEntity(
        [FromQuery] string tableName,
        [FromQuery] string partitionKey,
        [FromQuery] string rowKey)
    {
        try
        {
            var entity = await _tableService.GetEntityAsync(tableName, partitionKey, rowKey);

            if (entity == null)
                return NotFound(new { message = "Entity not found" });

            return Ok(entity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting entity");
            return StatusCode(500, new { message = "Error getting entity", error = ex.Message });
        }
    }

    [HttpGet("list")]
    public async Task<ActionResult<TableListResponseDto>> ListEntities([FromQuery] string tableName)
    {
        try
        {
            var result = await _tableService.ListEntitiesAsync(tableName);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing entities");
            return StatusCode(500, new { message = "Error listing entities", error = ex.Message });
        }
    }

    [HttpPut("update")]
    public async Task<ActionResult> UpdateEntity(
        [FromQuery] string tableName,
        [FromBody] TableEntityDto entity)
    {
        try
        {
            var result = await _tableService.UpdateEntityAsync(tableName, entity);

            if (!result)
                return NotFound(new { message = "Entity not found" });

            return Ok(new { message = "Entity updated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating entity");
            return StatusCode(500, new { message = "Error updating entity", error = ex.Message });
        }
    }

    [HttpDelete("delete")]
    public async Task<ActionResult> DeleteEntity(
        [FromQuery] string tableName,
        [FromQuery] string partitionKey,
        [FromQuery] string rowKey)
    {
        try
        {
            var result = await _tableService.DeleteEntityAsync(tableName, partitionKey, rowKey);

            if (!result)
                return NotFound(new { message = "Entity not found" });

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting entity");
            return StatusCode(500, new { message = "Error deleting entity", error = ex.Message });
        }
    }
}
