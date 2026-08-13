using Azure.Data.Tables;
using AzureStoragePoC.Models;

namespace AzureStoragePoC.Services;

public class TableEntity : ITableEntity
{
    public string PartitionKey { get; set; } = string.Empty;
    public string RowKey { get; set; } = string.Empty;
    public DateTimeOffset? Timestamp { get; set; }
    public Azure.ETag ETag { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }
}

public class TableService : ITableService
{
    private readonly TableClient _tableClient;
    private readonly ILogger<TableService> _logger;

    public TableService(TableClient tableClient, ILogger<TableService> logger)
    {
        _tableClient = tableClient;
        _logger = logger;
    }

    public async Task CreateEntityAsync(string tableName, TableEntityDto dto)
    {
        try
        {
            var entity = new TableEntity
            {
                PartitionKey = dto.PartitionKey,
                RowKey = dto.RowKey,
                Name = dto.Name,
                Email = dto.Email,
                Age = dto.Age
            };

            await _tableClient.AddEntityAsync(entity);
            _logger.LogInformation("Entity created in table {Table} with key {RowKey}", tableName, dto.RowKey);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating entity in table {Table}", tableName);
            throw;
        }
    }

    public async Task<TableEntityDto?> GetEntityAsync(string tableName, string partitionKey, string rowKey)
    {
        try
        {
            var entity = await _tableClient.GetEntityAsync<TableEntity>(partitionKey, rowKey);

            return new TableEntityDto
            {
                PartitionKey = entity.Value.PartitionKey,
                RowKey = entity.Value.RowKey,
                Name = entity.Value.Name,
                Email = entity.Value.Email,
                Age = entity.Value.Age
            };
        }
        catch (Azure.RequestFailedException ex) when (ex.Status == 404)
        {
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting entity from table {Table}", tableName);
            throw;
        }
    }

    public async Task<TableListResponseDto> ListEntitiesAsync(string tableName)
    {
        try
        {
            var entities = new List<TableEntityDto>();

            await foreach (var entity in _tableClient.QueryAsync<TableEntity>())
            {
                entities.Add(new TableEntityDto
                {
                    PartitionKey = entity.PartitionKey,
                    RowKey = entity.RowKey,
                    Name = entity.Name,
                    Email = entity.Email,
                    Age = entity.Age
                });
            }

            _logger.LogInformation("Listed {Count} entities from table {Table}", entities.Count, tableName);
            return new TableListResponseDto { Entities = entities };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing entities from table {Table}", tableName);
            throw;
        }
    }

    public async Task<bool> UpdateEntityAsync(string tableName, TableEntityDto dto)
    {
        try
        {
            var entity = new TableEntity
            {
                PartitionKey = dto.PartitionKey,
                RowKey = dto.RowKey,
                Name = dto.Name,
                Email = dto.Email,
                Age = dto.Age,
                ETag = Azure.ETag.All
            };

            await _tableClient.UpdateEntityAsync(entity, Azure.ETag.All);
            _logger.LogInformation("Entity updated in table {Table} with key {RowKey}", tableName, dto.RowKey);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating entity in table {Table}", tableName);
            return false;
        }
    }

    public async Task<bool> DeleteEntityAsync(string tableName, string partitionKey, string rowKey)
    {
        try
        {
            await _tableClient.DeleteEntityAsync(partitionKey, rowKey, Azure.ETag.All);
            _logger.LogInformation("Entity deleted from table {Table} with key {RowKey}", tableName, rowKey);
            return true;
        }
        catch (Azure.RequestFailedException ex) when (ex.Status == 404)
        {
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting entity from table {Table}", tableName);
            return false;
        }
    }
}
