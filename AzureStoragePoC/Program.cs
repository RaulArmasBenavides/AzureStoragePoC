using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using Azure.Data.Tables;
using AzureStoragePoC.Services;

namespace AzureStoragePoC;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var accountName = "devstoreaccount1";
        var accountKey = "Eby8vdM02xNOcqFlqUwJPLlmEtlCDXJ1OUzFT50uSRZ6IFsuFq2UVErCz4I6tq/K1SZFPTOtr/KBHBeksoGMGw==";

        var blobUri = new Uri("http://127.0.0.1:10000/devstoreaccount1");
        var queueUri = new Uri("http://127.0.0.1:10001/devstoreaccount1");
        var tableUri = new Uri("http://127.0.0.1:10002/devstoreaccount1");

        var cred = new Azure.Storage.StorageSharedKeyCredential(accountName, accountKey);

        // Configure Azure Storage clients
        builder.Services.AddScoped(_ => new BlobContainerClient(
            new Uri(blobUri, "demo"),
            cred
        ));

        builder.Services.AddScoped(_ => new QueueClient(
            new Uri(queueUri, "demo"),
            cred
        ));

        var tableConnStr = $"DefaultEndpointsProtocol=http;AccountName={accountName};AccountKey={accountKey};TableEndpoint=http://127.0.0.1:10002/";
        var tableServiceClient = new TableServiceClient(tableConnStr);
        builder.Services.AddScoped(_ => tableServiceClient.GetTableClient("demo"));

        // Register services
        builder.Services.AddScoped<IBlobService, BlobService>();
        builder.Services.AddScoped<IQueueService, QueueService>();
        builder.Services.AddScoped<ITableService, TableService>();

        // Add services to the container.
        builder.Services.AddAuthorization();
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}
