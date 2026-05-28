using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RealtimeFeed.Application.UseCases;
using RealtimeFeed.Consumer;
using RealtimeFeed.Infrastructure;
using RealtimeFeed.Infrastructure.Configuration;

var builder = Host.CreateApplicationBuilder(args);
var feedOptions = EnvironmentFeedOptions.Load();

builder.Services.AddRealtimeFeedInfrastructure(feedOptions);
builder.Services.AddSingleton<ConsumeRealtimeFeedUseCase>();
builder.Services.AddHostedService<ConsumerWorker>();

await builder.Build().RunAsync();
