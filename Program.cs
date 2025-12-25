var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services
    .AddIntegrationServices()
    .AddBusinessServices();

var app = builder.Build();

app.ConfigurePipeline();

app.Run();
