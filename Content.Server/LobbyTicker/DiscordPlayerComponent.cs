namespace Content.Server.LobbyTicker;

[RegisterComponent]
public sealed partial class DiscordPlayerComponent : Component
{
    [DataField]
    public ulong UserID;
}
