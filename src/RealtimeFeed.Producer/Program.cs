using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RealtimeFeed.Application.Services;
using RealtimeFeed.Application.UseCases;
using RealtimeFeed.Infrastructure;
using RealtimeFeed.Infrastructure.Configuration;
using RealtimeFeed.Producer;

var builder = Host.CreateApplicationBuilder(args);
var feedOptions = EnvironmentFeedOptions.Load();

builder.Services.AddRealtimeFeedInfrastructure(feedOptions);
builder.Services.AddSingleton(_ => new MarketTickFeedSimulator(feedOptions.Symbols));
builder.Services.AddSingleton<EnqueueRealtimeFeedUseCase>();
builder.Services.AddSingleton<DispatchOutboxMessagesUseCase>();
builder.Services.AddHostedService<ProducerWorker>();

await builder.Build().RunAsync();
