using CommuteShield.Infrastructure;
using CommuteShield.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<ReliabilityConsumerWorker>();

var host = builder.Build();
await host.RunAsync();
