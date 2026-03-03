using Robust.Shared.Configuration;
using Robust.Shared;

namespace Content.Server.Discord;

[CVarDefs]
public sealed partial class DiscordCCVars : CVars
{
    public static readonly CVarDef<string> Token =
        CVarDef.Create("discord.token", string.Empty, CVar.SERVERONLY | CVar.CONFIDENTIAL);
}
