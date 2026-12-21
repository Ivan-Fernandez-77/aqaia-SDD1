using EventPass.Application.Abstractions;
using EventPass.Application.Catalogue;
using EventPass.Infrastructure.Persistence;
using EventPass.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddPolicy("EventPassFrontend", policy =>
        policy
            .WithOrigins(
                "http://localhost:5173",
                "https://localhost:5173",
                "http://localhost:7224",
                "https://localhost:7224")
            .AllowAnyHeader()
            .AllowAnyMethod());
});
builder.Services.AddDbContext<EventPassDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("EventPassConnectionString")));
builder.Services.AddScoped<IEventPassRepository, EventPassRepository>();
builder.Services.AddScoped<CatalogueService>();
builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("EventPassFrontend");
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

await SeedPilotDataAsync(app.Services);

app.Run();

static async Task SeedPilotDataAsync(IServiceProvider services)
{
    await using var scope = services.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<EventPassDbContext>();
    await PilotDataSeeder.SeedAsync(dbContext, CancellationToken.None);
}

public partial class Program;
