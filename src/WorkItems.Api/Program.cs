using Microsoft.EntityFrameworkCore;
using WorkItems.Application.Abstractions;
using WorkItems.Application.Services;
using WorkItems.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();

builder.Services.AddDbContext<WorkItemsDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("WorkItems")
        ?? "Data Source=workitems.db"));

builder.Services.AddScoped<IWorkItemRepository, WorkItemRepository>();
builder.Services.AddScoped<WorkItemService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "Healthy", utc = DateTime.UtcNow }))
   .WithName("HealthCheck");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WorkItemsDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.Run();

public partial class Program;
