namespace Content.Server.LobbyTicker;

public sealed partial class DiscordLobbySystem
{
    private Dictionary<(ulong Guild, ulong Channel), Entity<DiscordLobbyComponent>> _lobbies = new();

    public Entity<LobbyComponent, DiscordLobbyComponent>? CreateLobby(ulong guild, ulong channel)
    {
        if (_lobbies.ContainsKey((guild, channel)))
            return null;

        var lobby = _lobby.CreateLobby();
        var component = new DiscordLobbyComponent() { GuildID = guild, ChannelID = channel };
        AddComp(lobby, component);
        _lobbies[(guild, channel)] = (lobby, component);
        return (lobby, lobby, component);
    }

    public Entity<LobbyComponent, DiscordLobbyComponent>? TryGetLobby(ulong guild, ulong channel)
    {
        if (_lobbies.TryGetValue((guild, channel), out var lobby))
            return (lobby, Comp<LobbyComponent>(lobby), lobby);

        return null;
    }

    public Entity<PlayerComponent, DiscordPlayerComponent>? Join(Entity<LobbyComponent, DiscordLobbyComponent> ent, ulong player)
    {
        foreach (var child in _lobby.GetChildren((ent, ent)))
        {
            if (!TryComp<DiscordPlayerComponent>(child, out var discordPlayer))
                continue;

            if (discordPlayer.UserID == player)
                return null;
        }

        var playerEnt = _lobby.NewPlayer(ent);
        var component = new DiscordPlayerComponent() { UserID = player };
        AddComp(playerEnt, component);

        _lobby.Join(playerEnt, ent);

        return (playerEnt, playerEnt, component);
    }

    public bool Leave(Entity<LobbyComponent, DiscordLobbyComponent> ent, ulong player)
    {
        foreach (var child in _lobby.GetChildren((ent, ent)))
        {
            if (!TryComp<DiscordPlayerComponent>(child, out var discordPlayer))
                continue;

            QueueDel(child);
            return true;
        }
        return false;
    }
}
