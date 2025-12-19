using NetCord.Gateway;
using NetCord.Hosting.Gateway;

namespace DailyDiscordTranscriptor.DiscordBot;

public static class Setup
{
    public static Action<GatewayClientOptions> AddIntents()
    {
        return options =>
        {
            options.Intents = GatewayIntents.GuildMessages
                         | GatewayIntents.DirectMessages
                         | GatewayIntents.MessageContent
                         | GatewayIntents.DirectMessageReactions
                         | GatewayIntents.GuildMessageReactions;
        };

    }
}