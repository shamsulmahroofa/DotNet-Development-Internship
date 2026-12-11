
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Messaging;

var builder = WebApplication.CreateBuilder(args);

// Register controllers
builder.Services.AddControllers();

// Configure SQLite database
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("OrderDatabase")
    )
);

// Configure ProductService HTTP client
builder.Services.AddHttpClient("ProductService", client =>
{
    var productServiceUrl = builder.Configuration["Services:ProductService"]
        ?? "http://localhost:5101/";

    client.BaseAddress = new Uri(productServiceUrl);
});

// Register RabbitMQ publisher
builder.Services.AddSingleton<OrderEventPublisher>();

// OpenAPI
builder.Services.AddOpenApi();

// Build application
var app = builder.Build();

// Configure HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

// Start application
app.Run();
