
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(_ =>
    new BlobServiceClient(
        builder.Configuration["AzureStorage:ConnectionString"]
    )
);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

string containerName =
    builder.Configuration["AzureStorage:ContainerName"]!;

// Upload file
app.MapPost("/files", async (
    IFormFile file,
    BlobServiceClient blobService) =>
{
    if (file.Length == 0)
        return Results.BadRequest("Empty file.");

    var container =
        blobService.GetBlobContainerClient(containerName);

    await container.CreateIfNotExistsAsync();

    string fileName =
        $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName)}";

    var blob = container.GetBlobClient(fileName);

    await using var stream = file.OpenReadStream();

    await blob.UploadAsync(
        stream,
        new BlobHttpHeaders
        {
            ContentType = file.ContentType
        });

    return Results.Ok(new
    {
        Message = "File uploaded successfully!",
        FileName = fileName
    });
})
.DisableAntiforgery();

// List files
app.MapGet("/files", async (
    BlobServiceClient blobService) =>
{
    var container =
        blobService.GetBlobContainerClient(containerName);

    await container.CreateIfNotExistsAsync();

    var files = new List<string>();

    await foreach (var blob in container.GetBlobsAsync())
    {
        files.Add(blob.Name);
    }

    return Results.Ok(files);
});

// Download file
app.MapGet("/files/{fileName}", async (
    string fileName,
    BlobServiceClient blobService) =>
{
    var container =
        blobService.GetBlobContainerClient(containerName);

    var blob = container.GetBlobClient(fileName);

    if (!await blob.ExistsAsync())
        return Results.NotFound("File not found.");

    var download = await blob.DownloadContentAsync();

    string contentType =
        download.Value.Details.ContentType
        ?? "application/octet-stream";

    return Results.File(
        download.Value.Content.ToArray(),
        contentType,
        fileName);
});

app.Run();
