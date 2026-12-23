using CommuteShield.Infrastructure;
using CommuteShield.Poller;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<PollerWorker>();

var host = builder.Build();
await host.RunAsync();
