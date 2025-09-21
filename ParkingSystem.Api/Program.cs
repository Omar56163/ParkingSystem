using ParkingSystem.Infrastructure;
using ParkingSystem.Api.Services;
using ParkingSystem.Api.Data;
using ParkingSystem.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Parking System API", Version = "v1" });
    c.TagActionsBy(api => new[] { api.GroupName ?? api.ActionDescriptor.RouteValues["controller"] });
});

// Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// MVC Controllers
builder.Services.AddControllers();

// SignalR
builder.Services.AddSignalR();
builder.Services.AddHostedService<BookingExpiryNotifier>();

// CORS for frontend during dev
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy => policy
        .WithOrigins("http://localhost:4200", "https://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()); // Important for SignalR
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Parking System API v1");
    c.RoutePrefix = string.Empty; // Serve Swagger UI at root
});

app.UseCors("AllowFrontend");

app.MapControllers();

app.MapHub<ParkingSystem.Api.RealTime.NotificationHub>("/hubs/notifications");

// Seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ParkingDbContext>();
    await SeedData.SeedAsync(context);
}

app.Run();

