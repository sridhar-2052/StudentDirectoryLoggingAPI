
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File(
        "logs/student-api-.txt",
        rollingInterval: RollingInterval.Day)
    .CreateLogger();

// Register Serilog
builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Start application with logging
try
{
    Log.Information("Student Directory Logging API is starting.");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Student Directory Logging API terminated unexpectedly.");
}
finally
{
    Log.CloseAndFlush();
}
