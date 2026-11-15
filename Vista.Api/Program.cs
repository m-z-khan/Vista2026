using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Vista.Api.Data;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("TrainersDbContext") ?? throw new InvalidOperationException("Connection string 'TrainersDbContext' not found.");

// Configure OpenAPI JSON options for .NET 10
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
});

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Register database context with the framework 
builder.Services.AddDbContext<TrainersDbContext>();

// Add the DbInitializer as a scoped service 
builder.Services.AddScoped<DbTestDataInitializer>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    AddTestData(app);
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Vista.Api v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Helper function to run the seeding (Synchronous) 

void AddTestData(IHost app)

{
    // We must create a new scope to retrieve scoped services 
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;

        // Get the DbTestDataInitializer service 
        var initializer = services.GetRequiredService<DbTestDataInitializer>();

        // Run the initialization logic (Synchronous) 
        initializer.Initialize();

    }
}