var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder
    .Services.AddDatabaseServices(builder.Configuration)
    .AddIntegrationServices()
    .AddBusinessServices()
    .AddAuthServices(builder.Configuration);

var app = builder.Build();

app.ConfigurePipeline();

app.Run();
