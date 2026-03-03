using Robust.Server.ServerStatus;
using Robust.Shared.ContentPack;
using Robust.Shared.Timing;

namespace Content.Server;

public sealed class EntryPoint : GameServer
{
    [Dependency] private readonly Content.Server.Discord.DiscordLink _discordLink = default!;
    [Dependency] private readonly IComponentFactory _factory = default!;
    [Dependency] private readonly IGameTiming _gameTiming = default!;

    public override void PreInit()
    {
        base.PreInit();

        ServerContentIoC.Register(Dependencies);
    }

    public override void Init()
    {
        base.Init();
        Dependencies.BuildGraph();
        Dependencies.InjectDependencies(this);

        _factory.DoAutoRegistrations();
        _factory.GenerateNetIds();
    }

    public override void PostInit()
    {
        base.PostInit();

        _discordLink.Initialize();
        _gameTiming.Paused = false;
    }

    protected override void Dispose(bool disposing)
    {
        _discordLink.Shutdown();
    }
}
