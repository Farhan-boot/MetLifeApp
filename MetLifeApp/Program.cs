using MetLifeApp.BackgroundQueue;
using MetLifeApp.Repository;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// -------------------- SERVICES --------------------

// Controllers
builder.Services.AddControllers();

// Swagger (SAFE & COMPATIBLE)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// MongoDB connection
var mongoConnection = builder.Configuration
    .GetSection("ConnectionString:DbConnection")
    .Value;

// MongoClient (Singleton)
builder.Services.AddSingleton<IMongoClient>(new MongoClient(mongoConnection));

// MongoDatabase (Singleton)
builder.Services.AddSingleton<IMongoDatabase>(sp =>
{
    var client = sp.GetRequiredService<IMongoClient>();
    var mongoUrl = new MongoUrl(mongoConnection);
    return client.GetDatabase(mongoUrl.DatabaseName);
});

// App services
builder.Services.AddSingleton<ProductRepository>();
builder.Services.AddHostedService<MongoQueueWorker>();

// -------------------- APP --------------------

var app = builder.Build();

// Swagger (Development only)
if (app.Environment.IsDevelopment())
{
   app.UseSwagger();
   app.UseSwaggerUI();
}

// Middleware
app.UseHttpsRedirection();
app.UseAuthorization();

// API routing
app.MapControllers();

// Optional root endpoint (for browser test)
app.MapGet("/", () => "MetLife API is running");

// Run
app.Run();
