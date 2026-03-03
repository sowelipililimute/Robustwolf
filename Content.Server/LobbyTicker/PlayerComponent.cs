using Content.Server.Relations;

namespace Content.Server.LobbyTicker;

[RegisterComponent]
public sealed partial class PlayerComponent : Component, IFamilyRelationChild
{
    /// <inheritdoc />
    [DataField]
    public EntityUid? Parent { get; set; }
}
