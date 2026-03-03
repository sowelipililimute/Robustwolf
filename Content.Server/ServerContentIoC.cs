namespace Content.Server;

internal static class ServerContentIoC
{
    public static void Register(IDependencyCollection deps)
    {
        deps.Register<Content.Server.Discord.DiscordLink>();
    }
}
