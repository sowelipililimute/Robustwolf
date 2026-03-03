using Content.Server.Relations;
using Robust.Shared.Serialization;

namespace Content.Server.LobbyTicker;

[RegisterComponent]
public sealed partial class LobbyComponent : Component, IFamilyRelationParent
{
    /// <inheritdoc />
    [DataField]
    public HashSet<EntityUid> Children { get; set; } = new();
}

[Serializable, NetSerializable]
public enum LobbyState
{
    Joining,
    Assigned,
    Playing,
}
