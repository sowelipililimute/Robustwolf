using Content.Server.Discord;
using Content.Server.Relations;
using NetCord.Rest;
using NetCord;

namespace Content.Server.LobbyTicker;

public sealed partial class DiscordLobbySystem : EntitySystem
{
    [Dependency] private readonly DiscordLink _discordLink = default!;
    [Dependency] private readonly LobbySystem _lobby = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<DiscordLobbyComponent, JoinedEvent<PlayerComponent, LobbyComponent>>(OnJoined);
        SubscribeLocalEvent<DiscordLobbyComponent, SeparatedEvent<PlayerComponent, LobbyComponent>>(OnSeparated);
        SubscribeLocalEvent<DiscordLobbyComponent, ComponentShutdown>(OnShutdown);
    }

    private void OnJoined(Entity<DiscordLobbyComponent> ent, ref JoinedEvent<PlayerComponent, LobbyComponent> args)
    {
        SendPlayerList((ent, args.Parent, ent));
    }

    private void OnSeparated(Entity<DiscordLobbyComponent> ent, ref SeparatedEvent<PlayerComponent, LobbyComponent> args)
    {
        SendPlayerList((ent, args.Parent, ent));
    }

    private void OnShutdown(Entity<DiscordLobbyComponent> ent, ref ComponentShutdown args)
    {
        _lobbies.Remove((ent.Comp.GuildID, ent.Comp.ChannelID));
        Task.Run(() => _discordLink.API.SendMessageAsync(ent.Comp.ChannelID, new()
            {
                Embeds = [new()
                {
                    Title = "lobbyDisbandedTitle"
                }],
            }));
    }

    private void SendPlayerList(Entity<LobbyComponent, DiscordLobbyComponent> ent)
    {
        var players = new List<string>();
        foreach (var child in _lobby.GetChildren((ent, ent)))
        {
            if (!TryComp<DiscordPlayerComponent>(child, out var discordPlayer))
                players.Add(MetaData(child).EntityName);
            else
                players.Add($"<@{discordPlayer.UserID}>");
        }
        if (players.Count < 1)
            return;

        Task.Run(() => _discordLink.API.SendMessageAsync(ent.Comp2.ChannelID, new()
            {
                Embeds = [new()
                {
                    Title = "partyListTitle",
                    Description = string.Join("\n", players)
                }],
                Components = [new ActionRowProperties()
                {
                    Components = [new ButtonProperties("join-game", "joinGameTitle", ButtonStyle.Primary)],
                }],
            }));
    }
}
