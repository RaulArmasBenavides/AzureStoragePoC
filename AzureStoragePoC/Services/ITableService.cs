using Azure.Data.Tables;
using AzureStoragePoC.Models;

namespace AzureStoragePoC.Services;

public interface ITableService
{
    Task CreateEntityAsync(string tableName, TableEntityDto entity);
    Task<TableEntityDto?> GetEntityAsync(string tableName, string partitionKey, string rowKey);
    Task<TableListResponseDto> ListEntitiesAsync(string tableName);
    Task<bool> UpdateEntityAsync(string tableName, TableEntityDto entity);
    Task<bool> DeleteEntityAsync(string tableName, string partitionKey, string rowKey);
}
