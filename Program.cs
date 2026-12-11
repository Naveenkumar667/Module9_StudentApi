
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        "logs/student-api-.txt",
        rollingInterval: RollingInterval.Day
    )
    .CreateLogger();

// Connect Serilog with ASP.NET Core
builder.Host.UseSerilog();

builder.Services.AddControllers();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

try
{
    Log.Information("Student API is starting");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Student API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
