using Robust.Shared.Prototypes;

namespace Content.Server.Roles;

[Prototype]
public sealed partial class MaskPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = default!;

    [DataField(required: true)]
    public float Strength;

    [DataField(required: true)]
    public string Emoji;

    [DataField]
    public int? AbsoluteMax;

    [DataField]
    public int MinimumPlayers = 0;

    [DataField]
    public float PopulationStrengthCoefficient = 1;
}
