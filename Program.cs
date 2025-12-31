using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddOpenApi();

builder
    .Services.AddDatabaseServices(builder.Configuration)
    .AddIntegrationServices()
    .AddBusinessServices()
    .AddAuthServices(builder.Configuration);

var app = builder.Build();

app.ConfigurePipeline();

app.Run();
