using Robust.Shared.Prototypes;

namespace Content.Server.Roles;

[Prototype]
public sealed partial class GenrePrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = default!;

    [DataField(required: true)]
    public List<ProtoId<TroupePrototype>> Troupes;
}
