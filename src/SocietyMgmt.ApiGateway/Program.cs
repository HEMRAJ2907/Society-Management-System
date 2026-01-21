using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/api-gateway-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add YARP Reverse Proxy
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "https://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngularDev");

app.MapReverseProxy();
app.MapHealthChecks("/health");

// Root endpoint with API info
app.MapGet("/", () => new
{
    Service = "Society Management API Gateway",
    Version = "1.0.0",
    Status = "Running",
    Endpoints = new
    {
        Auth = "/api/auth/*",
        Users = "/api/users/*",
        Societies = "/api/societies/*",
        Residents = "/api/residents/*",
        EntryExit = "/api/entry-exit/*",
        Health = "/health"
    }
});

Log.Information("API Gateway starting...");
app.Run();
