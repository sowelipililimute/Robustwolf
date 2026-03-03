using Content.Server.LobbyTicker;
using NetCord.Gateway;
using NetCord.Rest;
using NetCord;
using Robust.Shared.Asynchronous;
using Robust.Shared.Configuration;

namespace Content.Server.Discord;

public sealed class DiscordLink : IPostInjectInit
{
    [Dependency] private readonly IConfigurationManager _configuration = default!;
    [Dependency] private readonly IEntityManager _entity = default!;
    [Dependency] private readonly ILogManager _logManager = default!;
    [Dependency] private readonly ITaskManager _task = default!;

    private DiscordLobbySystem _discordLobby = default!;
    private LobbySystem _lobby = default!;

    private GatewayClient _gateway = default!;
    private RestClient _rest = default!;

    private ISawmill _discordSawmill = default!;
    private ISawmill _gatewaySawmill = default!;
    private ISawmill _restSawmill = default!;

    void IPostInjectInit.PostInject()
    {
        _discordSawmill = _logManager.GetSawmill("discord");
        _gatewaySawmill = _logManager.GetSawmill("discord.gateway");
        _restSawmill = _logManager.GetSawmill("discord.rest");
    }

    public RestClient API => _rest;

    public void Initialize()
    {
        _discordLobby = _entity.System<DiscordLobbySystem>();
        _lobby = _entity.System<LobbySystem>();

        if (_configuration.GetCVar(DiscordCCVars.Token) is not { } token || token == string.Empty)
        {
            throw new Exception("No Discord token specified.");
        }

        var botToken = new BotToken(token);
        _gateway = new GatewayClient(botToken, new GatewayClientConfiguration()
        {
            Intents = GatewayIntents.Guilds
                             | GatewayIntents.GuildUsers
                             | GatewayIntents.GuildMessages
                             | GatewayIntents.MessageContent
                             | GatewayIntents.DirectMessages,
            Logger = new SawmillLogger(_gatewaySawmill),
        });
        _rest = new RestClient(botToken, new RestClientConfiguration()
        {
            Logger = new SawmillLogger(_restSawmill),
        });
        _gateway.InteractionCreate += InteractionCreate;
        _gateway.Ready += _ =>
        {
            _discordSawmill.Info("Discord client ready.");
            return default;
        };

        Task.Run(async () =>
        {
            try
            {
                await _gateway.StartAsync();
                _discordSawmill.Info("Connected to Discord.");
            }
            catch (Exception e)
            {
                _discordSawmill.Error("Failed to connect to Discord!", e);
            }
        });
    }

    private async ValueTask InteractionCreate(Interaction interaction)
    {
        if (interaction is not SlashCommandInteraction command)
            return;

        if (command.GuildId is not { } guild)
            return;

        if (command.Data.Name == "create")
        {
            var ok = await _task.Run(() =>
            {
                if (_discordLobby.CreateLobby(guild, command.Channel.Id) is not { } lobby)
                    return false;

                _lobby.Initialize(lobby);
                _discordLobby.Join(lobby, command.User.Id);
                return true;
            });

            if (ok)
                await interaction.SendResponseAsync(InteractionCallback.Message("lobby is made :]"));
            else
                await interaction.SendResponseAsync(InteractionCallback.Message("lobby already exists"));
        }
        else if (command.Data.Name == "leave")
        {
            var ok = await _task.Run(() =>
            {
                if (_discordLobby.TryGetLobby(guild, command.Channel.Id) is not { } lobby)
                    return false;

                return _discordLobby.Leave(lobby, command.User.Id);
            });

            if (ok)
                await interaction.SendResponseAsync(InteractionCallback.Message("left..."));
            else
                await interaction.SendResponseAsync(InteractionCallback.Message("couldn't leave..."));
        }
    }

    public async Task Shutdown()
    {
        _discordSawmill.Info("Disconnecting from Discord.");
        _gateway.InteractionCreate -= InteractionCreate;

        await _gateway.CloseAsync();
        _gateway.Dispose();
        _gateway = null!;
        _rest.Dispose();
        _rest = null!;
    }
}

internal static class TaskManagerExt
{
    public static Task Run(this ITaskManager taskManager, Action callback)
    {
        var tcs = new TaskCompletionSource();

        taskManager.RunOnMainThread(() =>
        {
            try
            {
                callback();
                tcs.SetResult();
            }
            catch (Exception e)
            {
                tcs.SetException(e);
            }
        });

        return tcs.Task;
    }

    public static Task<T> Run<T>(this ITaskManager taskManager, Func<T> callback)
    {
        var tcs = new TaskCompletionSource<T>();

        taskManager.RunOnMainThread(() =>
        {
            try
            {
                tcs.SetResult(callback());
            }
            catch (Exception e)
            {
                tcs.SetException(e);
            }
        });

        return tcs.Task;
    }
}
