namespace Content.Server.LobbyTicker;

[RegisterComponent]
public sealed partial class DiscordLobbyComponent : Component
{
    [DataField]
    public ulong GuildID;

    [DataField]
    public ulong ChannelID;
}
