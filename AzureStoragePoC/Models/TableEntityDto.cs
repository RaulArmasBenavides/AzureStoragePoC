namespace AzureStoragePoC.Models;

public class TableEntityDto
{
    public string PartitionKey { get; set; } = string.Empty;
    public string RowKey { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }
}

public class TableListResponseDto
{
    public List<TableEntityDto> Entities { get; set; } = new();
}
