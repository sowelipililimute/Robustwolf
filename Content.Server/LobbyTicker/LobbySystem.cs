using Content.Server.Relations;

namespace Content.Server.LobbyTicker;

public sealed class LobbySystem : FamilyEntitySystem<PlayerComponent, LobbyComponent>
{
    public override bool ExpensiveRecursionChecks => true;

    [Dependency] private readonly SharedMapSystem _map = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<LobbyComponent, SeparatedEvent<PlayerComponent, LobbyComponent>>(OnSeparated);
    }

    private void OnSeparated(Entity<LobbyComponent> ent, ref SeparatedEvent<PlayerComponent, LobbyComponent> args)
    {
        if (GetChildren(ent).Count == 0)
        {
            QueueDel(ent);
        }
    }

    public Entity<LobbyComponent> CreateLobby()
    {
        var map = _map.CreateMap(runMapInit: false);
        var comp = EnsureComp<LobbyComponent>(map);

        return (map, comp);
    }

    public void Initialize(Entity<LobbyComponent> ent)
    {
        _map.InitializeMap(ent.Owner);
    }

    public Entity<PlayerComponent> NewPlayer(Entity<LobbyComponent> ent)
    {
        var player = Spawn();
        var comp = EnsureComp<PlayerComponent>(player);
        return (player, comp);
    }

    public void Join(Entity<PlayerComponent> player, Entity<LobbyComponent> lobby)
    {
        MakeRelated(player, lobby);
    }
}
