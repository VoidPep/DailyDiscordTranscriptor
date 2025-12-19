using DailyDiscordTranscriptor.DiscordBot;
using Microsoft.Extensions.Hosting;
using NetCord.Hosting.Gateway;

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddDiscordGateway(Setup.AddIntents())
    .AddGatewayHandlers(typeof(Program).Assembly);


var host = builder.Build();

await host.RunAsync();
