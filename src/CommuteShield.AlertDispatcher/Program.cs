using CommuteShield.AlertDispatcher;
using CommuteShield.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<AlertDispatcherWorker>();

var host = builder.Build();
await host.RunAsync();
