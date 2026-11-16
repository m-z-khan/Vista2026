using Vista.Web.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("WorkshopsContext") ?? throw new InvalidOperationException("Connection string 'WorkshopsContext' not found.");

// Add services to the container.
builder.Services.AddRazorPages();

// Register database context with the framework - this needs to be added manually
builder.Services.AddDbContext<WorkshopsContext>();

// Add the DbInitializer as a scoped service
builder.Services.AddScoped<DbTestDataInitializer>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
   else
{
    AddTestData(app);
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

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
